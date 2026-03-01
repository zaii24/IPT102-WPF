using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPFMajani.Stores;

namespace WPFMajani.ViewModels
{
	internal class MainViewModel : BaseViewModel
	{
		private readonly NavigationStore _store;

		public MainViewModel(NavigationStore store)
		{
			_store = store;
			_store.CurrentViewModelChanged += StoreCurrentViewModelChanged;
		}

		public override void Dispose()
		{
			_store.CurrentViewModelChanged -= StoreCurrentViewModelChanged;
			base.Dispose();
		}

		private void StoreCurrentViewModelChanged()
		{
			OnPropertyChanged(nameof(CurrentViewModel));
		}

		public BaseViewModel? CurrentViewModel => _store.CurrentViewModel;
	}
}
