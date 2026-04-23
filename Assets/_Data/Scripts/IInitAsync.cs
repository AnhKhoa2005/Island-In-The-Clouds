using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
public interface IInitAsync
{
    public UniTask Init(object args = null);
}
