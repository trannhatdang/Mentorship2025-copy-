using UnityEngine;

public class NormalInsElem : InsElem
{
    public override void ActiveIns()
    {
        base.ActiveIns();
        activeInsEventSO.RaiseEvent(true);
    }
}
