namespace PatcherEditor.Commands
{
    // Interface para todos os comandos do editor (Padrão Command)
    public interface IEditorCommand
    {
        void Execute(); // Executa a ação
        void Undo();    // Desfaz a ação
    }
}
