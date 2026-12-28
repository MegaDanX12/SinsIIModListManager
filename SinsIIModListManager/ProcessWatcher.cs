using Microsoft.Management.Infrastructure;
using SinsIIModListManager.Messages;
using CommunityToolkit.Mvvm.Messaging;
using SinsIIModListManager.ViewModels;
using System.Windows;
using Serilog;

namespace SinsIIModListManager
{
    /// <summary>
    /// Game process observer.
    /// </summary>
    public class ProcessWatcher : IObserver<CimSubscriptionResult>
    {
        public void OnCompleted()
        {
        }

        public void OnError(Exception error)
        {
            Log.Error($"Process events subscription error: {error.Message}");
            Log.Debug("Resubscribing to events...");
            GetViewmodelInstanceMessage message = new(typeof(MainViewmodel));
            MainViewmodel vm = (MainViewmodel)(ViewmodelBase)Utils.CrossViewmodelMessenger.Send(message);
            vm.SubscribeToProcessEvents(true);
        }

        public void OnNext(CimSubscriptionResult value)
        {
            if (value.Instance.CimSystemProperties.ClassName is "__InstanceCreationEvent")
            {
                GetViewmodelInstanceMessage message = new(typeof(MainViewmodel));
                MainViewmodel vm = (MainViewmodel)(ViewmodelBase)Utils.CrossViewmodelMessenger.Send(message);
                vm.IsGameRunning = true;
                //_ = MessageBox.Show(Resources.Resources.GameStartDetectedWarningMessageBoxText, Resources.Resources.GameRunningWarningMessageBoxTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else if (value.Instance.CimSystemProperties.ClassName is "__InstanceDeletionEvent")
            {
                GetViewmodelInstanceMessage message = new(typeof(MainViewmodel));
                MainViewmodel vm = (MainViewmodel)(ViewmodelBase)Utils.CrossViewmodelMessenger.Send(message);
                vm.IsGameRunning = false;
            }
        }
    }
}