using UnityEngine;

public class CharacterAnimationDriver : MonoBehaviour
{
    public enum DriverMode
    {
        PlayerInput,
        MovementVelocity,
        IdleOnly
    }

    [SerializeField] private DriverMode mode = DriverMode.MovementVelocity;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform animatedModel;
    [SerializeField] private string animatedModelName = "Ranger_02";
    [SerializeField] private RuntimeAnimatorController controller;
    [SerializeField] private Avatar avatar;
    [SerializeField] private bool addAnimatorToModel = true;
    [SerializeField] private string speedParameter = "Speed";
    [SerializeField] private float runSpeed = 5f;

    private Vector3 lastPosition;
    private int speedHash;

    private void Awake()
    {
        if (animator == null)
        {
            animator = FindOrCreateModelAnimator();
        }

        speedHash = Animator.StringToHash(speedParameter);
        lastPosition = transform.position;
    }

    private Animator FindOrCreateModelAnimator()
    {
        Transform targetModel = animatedModel;

        if (targetModel == null && !string.IsNullOrWhiteSpace(animatedModelName))
        {
            targetModel = transform.Find(animatedModelName);
        }

        if (targetModel == null)
        {
            Animator existingAnimator = GetComponentInChildren<Animator>();
            ApplyAnimatorAssets(existingAnimator);
            return existingAnimator;
        }

        Animator modelAnimator = targetModel.GetComponent<Animator>();

        if (modelAnimator == null && addAnimatorToModel)
        {
            modelAnimator = targetModel.gameObject.AddComponent<Animator>();
        }

        ApplyAnimatorAssets(modelAnimator);
        return modelAnimator;
    }

    private void ApplyAnimatorAssets(Animator targetAnimator)
    {
        if (targetAnimator == null)
        {
            return;
        }

        if (controller != null)
        {
            targetAnimator.runtimeAnimatorController = controller;
        }

        if (avatar != null)
        {
            targetAnimator.avatar = avatar;
        }

        targetAnimator.applyRootMotion = false;
    }

    private void Update()
    {
        if (animator == null || mode == DriverMode.IdleOnly)
        {
            return;
        }

        float animationSpeed = 0f;

        if (mode == DriverMode.PlayerInput)
        {
            Vector2 input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
            animationSpeed = Mathf.Clamp01(input.magnitude);
        }
        else
        {
            Vector3 movement = transform.position - lastPosition;
            movement.y = 0f;
            animationSpeed = Mathf.Clamp01(movement.magnitude / Mathf.Max(0.01f, runSpeed * Time.deltaTime));
        }

        animator.SetFloat(speedHash, animationSpeed);
        lastPosition = transform.position;
    }

    public void PlayHit()
    {
        if (animator != null)
        {
            animator.SetTrigger("Hit");
        }
    }
}
