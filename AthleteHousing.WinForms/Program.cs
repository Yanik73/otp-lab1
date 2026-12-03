using AthleteHousing.Core.Repositories;
using AthleteHousing.Core.Repositories.Implementations;
using AthleteHousing.Core.Services;
using AthleteHousing.WinForms.Forms;
using Unity;

namespace AthleteHousing.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        using var container = CreateContainer(args.Contains("--stubs"));
        using var main = container.Resolve<MainForm>();
        Application.Run(main);
    }

    private static IUnityContainer CreateContainer(bool useStubs)
    {
        var container = new UnityContainer();
        if (useStubs)
        {
            container.RegisterType<IAthleteRepository, AthleteRepositoryStub>();
            container.RegisterType<ISportTypeRepository, SportTypeRepositoryStub>();
            container.RegisterType<IHotelRepository, HotelRepositoryStub>();
            container.RegisterType<IHotelTypeRepository, HotelTypeRepositoryStub>();
            container.RegisterType<IRoomRepository, RoomRepositoryStub>();
            container.RegisterType<IPlacementRepository, PlacementRepositoryStub>();
        }
        else
        {
            container.RegisterSingleton<InMemoryStore>();
            container.RegisterType<IAthleteRepository, AthleteRepository>();
            container.RegisterType<ISportTypeRepository, SportTypeRepository>();
            container.RegisterType<IHotelRepository, HotelRepository>();
            container.RegisterType<IHotelTypeRepository, HotelTypeRepository>();
            container.RegisterType<IRoomRepository, RoomRepository>();
            container.RegisterType<IPlacementRepository, PlacementRepository>();
        }

        container.RegisterType<HotelOccupancy>();
        container.RegisterType<MainForm>();
        RegisterForm<AthleteListForm>(container);
        RegisterForm<SportTypeListForm>(container);
        RegisterForm<HotelListForm>(container);
        RegisterForm<HotelTypeListForm>(container);
        RegisterForm<RoomListForm>(container);
        RegisterForm<PlacementListForm>(container);
        RegisterForm<AthleteEditorForm>(container);
        RegisterForm<SportTypeEditorForm>(container);
        RegisterForm<HotelEditorForm>(container);
        RegisterForm<HotelTypeEditorForm>(container);
        RegisterForm<RoomEditorForm>(container);
        RegisterForm<PlacementEditorForm>(container);
        return container;
    }

    private static void RegisterForm<T>(IUnityContainer container) where T : Form
    {
        container.RegisterType<T>();
        container.RegisterFactory<Func<T>>(scope => new Func<T>(() => scope.Resolve<T>()));
    }
}
