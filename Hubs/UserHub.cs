using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;

namespace AppMapaSockets.Hubs
{
    public class UserHub : Hub
    {
        public async Task RegistrarUsuario(object usuario)
        {
            await Clients.All.SendAsync("RecibirUsuario", usuario);
        }
    }
}