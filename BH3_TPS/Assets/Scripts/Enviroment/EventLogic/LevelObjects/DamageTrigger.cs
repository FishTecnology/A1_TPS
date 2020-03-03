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
            CharacterStats charaStats = other.GetComponent<CharacterStats>();
            if (charaStats)
            {
                charaStats.ReduceHP(_damage);
            }
        }
    }
}
