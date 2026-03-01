using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPFMajani.Services;

namespace WPFMajani.Commands;

public class OpenNavigateToRoomManagentCommand : CommandBase
{
	private readonly INavigationService _createRoomNavigationService;
	public OpenNavigateToRoomManagentCommand(INavigationService createRoomNavigationService)
	{
		_createRoomNavigationService = createRoomNavigationService;
	}

	public override void Execute(object? parameter)
	{
		_createRoomNavigationService.Navigate();
	}
}
