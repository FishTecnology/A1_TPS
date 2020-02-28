using UnityEngine;
using System.Collections;


    public enum LoadState
    {
        Init,
        WaitLoad,
        Loading,
        Complete
    }
    public abstract class LoaderBase
    {
        protected abstract IEnumerator LoadFuncEnnumerator();
        protected abstract void OnReuse();
        protected abstract void OnRecycle();
        protected abstract void ResetData();
    }

