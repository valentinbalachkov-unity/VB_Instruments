namespace UI.UIService.Interfaces 
{
    public interface IUIWindow
    {
        public bool IsOverlay { get; set; }
        void Show();    
        void Hide();
    }
}
