using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPFMajani.Stores;
using WPFMajani.ViewModels;

namespace WPFMajani.Services;

public class NavigationService<T> : INavigationService where T : BaseViewModel
{
	private readonly NavigationStore _store;
	private readonly Func<T> _createViewModel;

	public NavigationService(NavigationStore store, Func<T> createViewModel)
	{
		_store = store;
		_createViewModel = createViewModel;
	}

	public void Navigate()
	{
		_store.CurrentViewModel = _createViewModel();
	}
}

