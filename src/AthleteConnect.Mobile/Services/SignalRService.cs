using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Mobile.Services
{
    public class SignalRService
    {
        private HubConnection _connection;

        public event Action<Guid, string> OnMessageReceived;

        public async Task ConnectAsync()
        {
            _connection = new HubConnectionBuilder()
                .WithUrl("https://yourapi.com/chatHub")
                .Build();


            _connection.On<Guid, string>("ReceiveMessage", (user, message) =>
            {
                OnMessageReceived?.Invoke(user, message);
            });


            await _connection.StartAsync();
        }


        public async Task SendMessage(Guid userId, string message)
        {
            if (_connection.State == HubConnectionState.Connected)
            {
                await _connection.InvokeAsync("SendMessage", userId, message);
            }
        }

    }
}
