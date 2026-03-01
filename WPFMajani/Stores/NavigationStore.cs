using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPFMajani.ViewModels;

namespace WPFMajani.Stores;

public class NavigationStore
{
	private BaseViewModel? _currentViewModel;

	public Action? CurrentViewModelChanged;

	public BaseViewModel? CurrentViewModel
	{
		get => _currentViewModel;
		set
		{
			_currentViewModel?.Dispose();
			_currentViewModel = value;
			OnCurrentViewModelChanged();
		}
	}

	public void Close()
	{
		_currentViewModel?.Dispose();
		_currentViewModel = null;
		OnCurrentViewModelChanged();
	}

	private void OnCurrentViewModelChanged()
	{
		CurrentViewModelChanged?.Invoke();
	}
}
