using UnityEngine;
using System.Collections;

namespace TopDown
{
    public class DamageTrigger : MonoBehaviour
    {

        [SerializeField]
        int _damage = 10;

        void OnTriggerEnter(Collider other)
        {
            if (other.isTrigger)
                return;
            //Living monobehavior
            CharacterStats health = other.GetComponent<CharacterStats>();
            if (health)
            {
                health.ReduceHP(_damage);
            }
        }
    }
}
