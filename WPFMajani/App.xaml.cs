using FrameworkMajani;
using FrameworkMajani.Queries;
using MajaniFramework.Commands;
using MajaniRepository;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Configuration;
using System.Data;
using System.Windows;
using WPFMajani.Services;
using WPFMajani.Stores;
using WPFMajani.ViewModels;
using WPFMajani.Views;
using DomainMajani.Queries;
using DomainMajani.Commands;

namespace WPFMajani
{
	/// <summary>
	/// Interaction logic for App.xaml
	/// This is the application entry point that configures Dependency Injection (DI)
	/// and sets up the entire application structure.
	/// 
	/// FLOW:
	/// 1. Constructor runs → Sets up DI container with all services
	/// 2. OnStartup runs → Initializes the app and shows main window
	/// 3. OnExit runs → Cleans up resources when app closes
	/// </summary>
	public partial class App : Application
	{
		/// <summary>
		/// _host is the service container that manages all application objects (services, viewmodels, etc.)
		/// It's a singleton - only ONE instance exists for the entire app lifetime
		/// </summary>
		private readonly IHost _host;

		/// <summary>
		/// Constructor - Runs when the application starts
		/// 
		/// PURPOSE: Create and configure the Dependency Injection (DI) container
		/// A DI container is like a factory that knows how to create all objects the app needs
		/// 
		/// ANALOGY: Think of it as a restaurant kitchen:
		/// - We tell the kitchen (DI) what ingredients (objects) we need
		/// - When we ask for a meal (service), the kitchen creates and gives it to us
		/// - If we ask twice, the kitchen remembers the recipe and makes the same way (Singleton)
		/// </summary>
		public App()
		{
			// Step 1: Create a host builder (the foundation of our DI container)
			_host = Host.CreateDefaultBuilder()
			.ConfigureServices((context, services) =>
			{
				// ========== LAYER 1: DATA ACCESS (Repository) ==========
				// Register the Repository - the single point for ALL database access
				// Singleton = Only ONE copy exists throughout the app
				// This Repository handles all connections to SQL Server
				services.AddSingleton<Repository>();

				// ========== LAYER 2: BUSINESS LOGIC (Commands) ==========
				// Register CRUD commands - these contain the business rules
				// Each command is a Singleton because they don't store state (they're stateless)
				// They only call the Repository to do work
				
				// Create Room Command - adds a new room to the database
				services.AddSingleton<ICreateRoom, CreateRoom>();
				
				// Update Room Command - modifies an existing room
				services.AddSingleton<IUpdateRoom, UpdateRoom>();
				
				// Delete Room Command - removes a room from the database
				services.AddSingleton<IDeleteRoom, DeleteRoom>();
				
				// Get Room By Number Query - searches for a specific room
				services.AddSingleton<IGetRoomByNumber, GetRoomByNumber>();
				
				// Get All Rooms Query - retrieves all rooms (used when ManageRoom screen loads)
				services.AddSingleton<IGetAllRooms, GetAllRooms>();

				// ========== LAYER 3: NAVIGATION ==========
				// Register the NavigationStore - keeps track of which screen is currently displayed
				// Singleton = Only one store exists, shared by entire app
				// When NavigationStore changes which ViewModel it holds, the UI automatically updates
				services.AddSingleton<NavigationStore>();

				// Register the default Navigation Service using a factory method
				// This service navigates to the Home screen when the app starts
				// We use a custom factory because we need to pass specific parameters
				services.AddSingleton<INavigationService>(services => CreateDefaultNavigationService(services));

				// ========== LAYER 4: PRESENTATION (ViewModels) ==========
				// Register ViewModels using factory methods (private methods below)
				// Factory methods allow us to customize how each ViewModel is created
				// with all its required dependencies
				
				// HomeViewModel - The first screen user sees
				// Singleton = Reuses same instance if navigated back to home
				services.AddSingleton<HomeViewModel>(services => CreateHomeViewModel(services));
				
				// MainViewModel - The main application window
				// Holds the NavigationStore and displays the current screen
				// Singleton = Only one main window for the app
				services.AddSingleton<MainViewModel>(services => CreateMainViewModel(services));
				
				// ManageRoomViewModel - The room management screen
				// Displays rooms and handles all room CRUD operations
				// Singleton = Reuses same instance if navigated back to it
				services.AddSingleton<ManageRoomViewModel>(services => CreateManageRoomViewModel(services));

				// ========== UI VIEWS ==========
				// Register the MainView (the main application window)
				// Transient = Creates a new instance each time (though typically only created once)
				// We manually set the DataContext to MainViewModel so they're connected
				services.AddTransient<MainView>((services) => new MainView()
				{
					// DataContext tells WPF which ViewModel to bind to
					// This makes the UI automatically get data and commands from MainViewModel
					DataContext = services.GetRequiredService<MainViewModel>()
				});
			})
			// Step 2: Build the host - this creates the actual DI container
			.Build();
		}

		/// <summary>
		/// Factory Method: Creates MainViewModel with its dependencies
		/// 
		/// MainViewModel is the "brain" of the main window
		/// It needs the NavigationStore so it can detect when the current screen changes
		/// and notify the UI to update
		/// </summary>
		private MainViewModel CreateMainViewModel(IServiceProvider services)
		{
			return new MainViewModel(
				store: services.GetRequiredService<NavigationStore>());
		}

		/// <summary>
		/// Factory Method: Creates the default Navigation Service
		/// 
		/// This service is used to navigate TO THE HOME SCREEN when the app starts
		/// It's called "default" because it's the first screen the user sees
		/// 
		/// TYPE PARAMETER: <HomeViewModel>
		/// This means this navigation service will create a HomeViewModel when called
		/// </summary>
		private INavigationService CreateDefaultNavigationService(IServiceProvider services)
		{
			// NavigationService<T> is generic - it can navigate to ANY ViewModel type
			// We pass:
			// 1. The NavigationStore - where the ViewModel gets stored
			// 2. A factory function that creates the HomeViewModel
			return new NavigationService<HomeViewModel>(
				store: services.GetRequiredService<NavigationStore>(),
				// This lambda function is called when NavigationService.Navigate() executes
				// It gets a fresh HomeViewModel from the DI container
				createViewModel: () => services.GetRequiredService<HomeViewModel>());
		}

		/// <summary>
		/// Factory Method: Creates HomeViewModel with its dependencies
		/// 
		/// HomeViewModel is the first screen the user sees
		/// It only needs ONE thing: the navigation service to go to the ManageRoom screen
		/// </summary>
		private HomeViewModel CreateHomeViewModel(IServiceProvider services)
		{
			return new HomeViewModel(
				// Pass the "Add Room" navigation service
				// When user clicks "Add Room" button, this service navigates to ManageRoom screen
				addRoomNavigationService: CreateAddRoomNavigationService(services));
		}

		/// <summary>
		/// Factory Method: Creates Navigation Service for going TO ADD/MANAGE ROOM screen
		/// 
		/// TYPE PARAMETER: <ManageRoomViewModel>
		/// This navigation service will create a ManageRoomViewModel when called
		/// 
		/// Used by: HomeViewModel (for "Add Room" button)
		/// </summary>
		private INavigationService CreateAddRoomNavigationService(IServiceProvider services)
		{
			return new NavigationService<ManageRoomViewModel>(
				store: services.GetRequiredService<NavigationStore>(),
				// When this service navigates, it creates a fresh ManageRoomViewModel
				createViewModel: () => services.GetRequiredService<ManageRoomViewModel>());
		}

		/// <summary>
		/// Factory Method: Creates Navigation Service for going BACK TO HOME screen
		/// 
		/// TYPE PARAMETER: <HomeViewModel>
		/// This navigation service will create a HomeViewModel when called
		/// 
		/// Used by: ManageRoomViewModel (for "Back" button)
		/// </summary>
		private INavigationService CreateBackToHomeNavigationService(IServiceProvider services)
		{
			return new NavigationService<HomeViewModel>(
				store: services.GetRequiredService<NavigationStore>(),
				createViewModel: () => services.GetRequiredService<HomeViewModel>());
		}

		/// <summary>
		/// Factory Method: Creates ManageRoomViewModel with all its dependencies
		/// 
		/// ManageRoomViewModel is the screen where user can:
		/// - See all existing rooms (list)
		/// - Create a new room (form)
		/// - Update an existing room
		/// - Delete a room
		/// - Search for a room by number
		/// 
		/// It needs MANY dependencies because it handles many operations:
		/// 1. Navigation service (for "Back" button)
		/// 2. All 5 CRUD commands (Create, Update, Delete, GetByNumber, GetAll)
		/// </summary>
		private ManageRoomViewModel CreateManageRoomViewModel(IServiceProvider services)
		{
			return new ManageRoomViewModel(
				// Navigation service to go back to home screen
				navigationService: CreateBackToHomeNavigationService(services),
				
				// Command to create a new room
				createRoom: services.GetRequiredService<ICreateRoom>(),
				
				// Command to update an existing room
				updateRoom: services.GetRequiredService<IUpdateRoom>(),
				
				// Command to delete a room
				deleteRoom: services.GetRequiredService<IDeleteRoom>(),
				
				// Query to find a room by its number
				getRoomByNumber: services.GetRequiredService<IGetRoomByNumber>(),
				
				// Query to get all rooms (used when screen first loads)
				getAllRooms: services.GetRequiredService<IGetAllRooms>());
		}

		/// <summary>
		/// OnStartup - Called by WPF when the application launches
		/// 
		/// SEQUENCE:
		/// 1. Start the host (initializes all services)
		/// 2. Navigate to the Home screen
		/// 3. Get the main window from the DI container
		/// 4. Display the main window to the user
		/// </summary>
		protected override void OnStartup(StartupEventArgs e)
		{
			// Step 1: Start the host asynchronously
			// This initializes all the services we registered in the constructor
			_host.StartAsync();

			// Step 2: Get the default Navigation Service from the DI container
			// This is the service we configured to navigate to the Home screen
			var navigationService = _host.Services.GetRequiredService<INavigationService>();
			
			// Step 3: Execute the navigation
			// This calls NavigationService.Navigate()
			// Which creates a HomeViewModel and puts it in the NavigationStore
			// Which makes the main window display the Home screen
			navigationService.Navigate();

			// Step 4: Get the MainView (main application window) from the DI container
			// Remember: we already set its DataContext to MainViewModel in the constructor
			MainWindow = _host.Services.GetRequiredService<MainView>();
			
			// Step 5: Display the window to the user
			MainWindow.Show();

			// Call the base implementation (standard WPF practice)
			base.OnStartup(e);
		}

		/// <summary>
		/// OnExit - Called by WPF when the application closes
		/// 
		/// RESPONSIBILITY: Clean up resources
		/// 
		/// We need to:
		/// 1. Stop the host (shutdown all services gracefully)
		/// 2. Dispose the host (free up memory and resources)
		/// </summary>
		protected override void OnExit(ExitEventArgs e)
		{
			// Step 1: Stop the host asynchronously
			// This tells all services to shut down gracefully
			_host.StopAsync();

			// Step 2: Dispose the host
			// This releases all resources held by the DI container and services
			_host.Dispose();

			// Call the base implementation (standard WPF practice)
			base.OnExit(e);
		}
	}
}

