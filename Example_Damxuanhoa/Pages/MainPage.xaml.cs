using Example_Damxuanhoa.Models;
using Example_Damxuanhoa.PageModels;

#if WINDOWS
using Example_Damxuanhoa.Behaviors;
#endif

namespace Example_Damxuanhoa.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
#if WINDOWS
    		ProjectsCollectionView.Behaviors.Add(new SingleSelectionKeyboardGuardBehavior());
    		TasksCollectionView.Behaviors.Add(new SingleSelectionKeyboardGuardBehavior());
#endif
        }
    }
}
