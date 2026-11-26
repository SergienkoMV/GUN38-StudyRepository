public interface IGameplayCommand

//интерфейс, описывающий метод void Interact(Cell cell), реализация которого должна обрабатывать взаимодействие игрока с игровым полем и регистрировать действия 
{
    public void Interact(Cell cell);

    public void ClearCellList();
}
