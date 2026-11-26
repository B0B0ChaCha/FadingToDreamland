
public interface IInteractable
{
    string GetInteractionPrompt(); //Returns the text displayed to the player

    bool CanInteract(); //Checks whether interaction is currently allowed

    void Interact(); //Executes the object's unique behaviour
}
