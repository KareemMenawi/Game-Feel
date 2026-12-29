using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public PoolManager PoolManager {  get; private set; }
    protected override void Awake()
    {
        base.Awake();
        PoolManager = GetComponent<PoolManager>();
    }
}
