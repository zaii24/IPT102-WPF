using DomainMajani.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainMajani.Commands;

public interface IDeleteRoom
{
	Task Execute(RoomModel model);
}
