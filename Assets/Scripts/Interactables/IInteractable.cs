namespace Interactables
{
    public interface IInteractable
    {
        public void Interact(Player player);
        public void Select();
        public void Deselect();
        public bool CanInteract(Player player);
    }
}