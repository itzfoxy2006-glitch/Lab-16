using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjectionDP
{
    internal class MessageService
    {
        private readonly IMessageSender _sender;
        public MessageService(IMessageSender sender)
        {
            _sender = sender;
        }
    public void Notify()
        {
            _sender.SendMessage("Welcome to DI Pattern!");
        }
    }
}

