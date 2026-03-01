using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WPFMajani.Services;
using WPFMajani.Commands;

namespace WPFMajani.ViewModels;

public class HomeViewModel : BaseViewModel
{

	private readonly INavigationService _addRoomNavigationService;

	public HomeViewModel(INavigationService addRoomNavigationService)
	{
		_addRoomNavigationService = addRoomNavigationService;

		AddRoomCommand = new OpenNavigateToRoomManagentCommand(_addRoomNavigationService);
	}

	public ICommand AddRoomCommand { get; }

}
