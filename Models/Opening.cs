namespace InteriorFinishAPI.Models
{
    public class Opening
    {
        public Opening(Wall Base, decimal Width, decimal Height)
        {
            this.BaseElement = Base;
            this.Width = Width;
            this.Height = Height;
            BaseElement.SubstructOpening(Height * Width);
        }
        private decimal Width { get; set; }
        private decimal Height { get; set; }
        private Wall BaseElement { get; set; }
    }
}
