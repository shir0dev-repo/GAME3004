using UnityEngine;

public class Spike : MonoBehaviour
{
    public Animator _animator;

    private void ResetTrigger()
    {
        _animator.ResetTrigger("_Retract");
        _animator.SetTrigger("_Retract");
    }

    private void OnTriggerEnter(Collider other)
    {
        _animator.ResetTrigger("_Attack");
        _animator.SetTrigger("_Attack");

        Invoke(nameof(ResetTrigger), 1.0f);

        if (other.TryGetComponent(out Lab2HPBar hp))
        {
            hp.SetValue(1);
        }
    }
}
