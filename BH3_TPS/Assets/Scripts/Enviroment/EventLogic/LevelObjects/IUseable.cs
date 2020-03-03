using UnityEngine;


 public interface IUseable
 {

        void OnUse(UnityEngine.GameObject user);
        bool CanBeUsed(UnityEngine.GameObject user);
  } 

