using System;
using System.Collections.Concurrent;
using Cysharp.Threading.Tasks;
using UnityEngine;
public static class AtkOrderEventChannel
{
    public static Action<IPlayable> OnSendAtkRequest;
    public static void RaiseEvent(IPlayable playable)
    {
        OnSendAtkRequest?.Invoke(playable);
    }
}
public class AtkOrderManager : MonoBehaviour
{
    private ConcurrentQueue<IPlayable> atkOrderQueue = new ConcurrentQueue<IPlayable>();
    private bool isProcessing = false;
    private void OnEnable()
    {
        AtkOrderEventChannel.OnSendAtkRequest += SendAtkRequsest;
    }
    private void OnDisable()
    {
        AtkOrderEventChannel.OnSendAtkRequest -= SendAtkRequsest;
    }
    private void SendAtkRequsest(IPlayable playable)
    {
        atkOrderQueue.Enqueue(playable);
        if (!isProcessing)
        {
            ProcessAtkRequest();
        }
    }
    private async void ProcessAtkRequest()
    {
        try
        {
            isProcessing = true;
            while (atkOrderQueue.TryDequeue(out IPlayable playable))
            {
                playable.HandleAtkRequest();
                await UniTask.Delay(1000, cancellationToken: this.GetCancellationTokenOnDestroy()); // Wait for 1 second before processing the next request
            }
            isProcessing = false;
        }
        catch (OperationCanceledException)
        {

        }

    }
}
