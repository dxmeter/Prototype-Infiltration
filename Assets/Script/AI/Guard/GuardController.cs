using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

/// Squelette d'infrastructure du GuardController - Séance 07 (FSM IA).
/// Ce script sert de "Blackboard" (contexte partagé) pour les états de la FSM.

[RequireComponent(typeof(NavMeshAgent))]
public class GuardController : MonoBehaviour
{
    [Header("Perception & Vision")]
    [Tooltip("Distance maximale à laquelle le garde peut voir.")]
    [SerializeField] private float viewDistance = 12f;
    
    [Tooltip("Angle total du cône de vision en degrés (ex: 90° = 45° de chaque côté).")]
    [Range(10f, 180f)]
    [SerializeField] private float viewAngle = 90f;
    
    [Tooltip("Masque des calques occultant la vue (Murs) et incluant la Target (Joueur).")]
    [SerializeField] private LayerMask lineOfSightMask;
    
    [Tooltip("Point d'origine des yeux pour les raycasts de détection.")]
    [SerializeField] private Transform eyesOrigin;

    [Header("Cible & Navigation")]
    [Tooltip("Référence vers le joueur à traquer.")]
    [SerializeField] private Transform target;
    
    [Tooltip("Ensemble ordonné des points de passage pour la ronde.")]
    [SerializeField] private Transform[] patrolWaypoints;
    
    [Tooltip("Distance minimale pour considérer qu'un waypoint est atteint.")]
    [SerializeField] private float waypointTolerance = 1.0f;
    
    [Tooltip("Temps d'attente à chaque waypoint en secondes.")]
    [SerializeField] private float waypointWaitTime = 2.0f;

    [Header("Paramètres d'Engagement")]
    [Tooltip("Distance en dessous de laquelle le garde s'arrête pour tirer.")]
    [SerializeField] private float attackRange = 5f;
    
    [Tooltip("Délai minimal entre deux tirs successifs.")]
    [SerializeField] private float fireRate = 1.0f;
    
    [Tooltip("Temps pendant lequel le garde cherche la cible après l'avoir perdue de vue.")]
    [SerializeField] private float memoryDuration = 3.0f;

    [Header("Événements de Combat")]
    [Tooltip("Événement déclenché à chaque coup de feu (brancher VFX/SFX/Dégâts).")]
    public UnityEvent onShoot;

    // --- Composants internes ---
    private NavMeshAgent agent;
    private int currentWaypointIndex = 0;
    private float lastSeenTime = -999f;
    private Vector3 lastKnownPosition;

    // Déclaration de l'instance StateMachine et des instances de nos états.
    private StateMachine stateMachine;
    private GuardPatrolState patrolState;
    private GuardAlertState alertState;
    private GuardShootingState shootingState;

    // Retourne le nom de l'état actuel de l'IA (ou "Uninitialized" si aucun état n'est défini).
    public string CurrentStateName => stateMachine != null && stateMachine.CurrentState != null 
        ? stateMachine.CurrentState.GetType().Name 
        : "Uninitialized";

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (eyesOrigin == null) eyesOrigin = transform;

        // Création des différents états que l'on donne à une référence, le garde.
        stateMachine = new StateMachine();
        patrolState = new GuardPatrolState(this);
        alertState = new GuardAlertState(this);
        shootingState = new GuardShootingState(this);
    }

    private void Start()
    {
        // On met l'état de patrouille lors du démarrage en premier comportement.
        stateMachine.Initialize(patrolState);
    }

    private void Update()
    {
        // Mise à jour de StateMachine à chaque frame. 
        stateMachine.Update();
    }

    // =========================================================================
    // API PUBLIQUE POUR LES ÉTATS (MÉTHODES DE CONTEXTE)
    // =========================================================================

    #region Méthodes de Transition (Appelées par les IState)

    // Méthodes permettant de changer l'état actif du garde.
    public void SwitchToPatrol() => stateMachine.ChangeState(patrolState);
    public void SwitchToAlert() => stateMachine.ChangeState(alertState);
    public void SwitchToShooting() => stateMachine.ChangeState(shootingState);

    #endregion


    #region Perception & Vision (Maths 3D)

    /// Évalue si la cible est visible en combinant : Test de distance sphérique, Cône de vision par Produit Scalaire (Vector3.Dot), Test d'occlusion par Raycast.
    public bool CanSeeTarget()
    {
        if (target == null) return false;

        // Calcul de la direction et distance vers le joueur par rapport au garde.
        Vector3 vectorToTarget = target.position - eyesOrigin.position;
        float distanceToTarget = vectorToTarget.magnitude;

        // 1. Filtre de portée
        if (distanceToTarget > viewDistance) return false;

        // 2. Filtre d'angle (Dot Product)
        Vector3 dirToTarget = vectorToTarget.normalized;
        float cosHalfAngle = Mathf.Cos((viewAngle * 0.5f) * Mathf.Deg2Rad);
        
        // Si le produit scalaire est inférieur au cosinus du demi-angle, la cible est hors du cône
        if (Vector3.Dot(eyesOrigin.forward, dirToTarget) < cosHalfAngle) return false;

        // 3. Filtre d'occlusion (Raycast)
        if (Physics.Raycast(eyesOrigin.position, dirToTarget, out RaycastHit hit, viewDistance, lineOfSightMask))
        {
            // Vérifie si le premier obstacle percuté est bien la cible (ou l'un de ses enfants)
            if (hit.transform == target || hit.transform.IsChildOf(target))
            {
                lastKnownPosition = target.position;
                lastSeenTime = Time.time;
                return true;
            }
        }

        return false;
    }

    // Vérifie si la cible est suffisamment proche pour être attaquée.
    public bool IsTargetInAttackRange()
    {
        if (target == null) return false;
        return Vector3.Distance(transform.position, target.position) <= attackRange;
    }

    // Vérifie si le garde n'a pas vu la cible depuis plus longtemps que sa durée de mémoire.
    public bool HasLostTargetTimeout()
    {
        return Time.time - lastSeenTime > memoryDuration;
    }

    // Fait tourner progressivement le garde vers la cible sur l'axe horizontal.
    public void FaceTarget()
    {
        if (target == null) return;
        Vector3 direction = (target.position - transform.position).normalized;
        direction.y = 0; // Bloque la rotation sur l'axe horizontal
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 10f);
        }
    }

    // Délcanche l'évènement tir.
    public void ExecuteShoot()
    {
        onShoot?.Invoke();
    }

    #endregion


    #region Navigation & Patrouille

    // Retourne le point de patrouille actuellement ciblé par le garde.
    public Transform GetCurrentWaypoint()
    {
        if (patrolWaypoints == null || patrolWaypoints.Length == 0) return null;
        return patrolWaypoints[currentWaypointIndex];
    }

    // Passe au waypoint suivant et revient au premier lorsque le dernier est atteint.
    public void AdvanceToNextWaypoint()
    {
        if (patrolWaypoints == null || patrolWaypoints.Length == 0) return;
        currentWaypointIndex = (currentWaypointIndex + 1) % patrolWaypoints.Length;
    }

    // Vérifie si le garde est réellement arrivé à sa destination.
    public bool HasReachedCurrentDestination()
    {
        if (!agent.pathPending)
        {
            if (agent.remainingDistance <= waypointTolerance)
            {
                return !agent.hasPath || agent.velocity.sqrMagnitude == 0f;
            }
        }
        return false;
    }

    // Déplace le garde vers une destination si son NavMeshAgent est actif.
    public void MoveTo(Vector3 destination)
    {
        if (agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.SetDestination(destination);
        }
    }

    // Arrête le déplacement du garde et efface son chemin actuel.
    public void StopMoving()
    {
        if (agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
    }

    #endregion


    #region Getters de configuration (Utilisés par les états)

    // Permet d'accéder à une variable privée depuis d'autres scripts sans pouvoir la modifier.
    // Sont des getters ne possède pas d'utilité autre dans ce script que pour pouvoir être utilisés dans d'autres scrpits.
    public Transform Target => target;
    public Vector3 LastKnownPosition => lastKnownPosition;
    public float WaypointWaitTime => waypointWaitTime;
    public float FireRate => fireRate;
    public float ViewDistance => viewDistance;
    public float ViewAngle => viewAngle;

    #endregion

    private void OnDrawGizmosSelected()
    {
        // Gizmos de base dans la scène pour assister le placement des designers.
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}