using System;
using System.Collections.Generic;

namespace PatcherEditor.Commands
{
    // Gerenciador de Comandos (Invoker)
    public class EditorCommandManager
    {
        private Stack<IEditorCommand> _undoStack = new Stack<IEditorCommand>();
        private Stack<IEditorCommand> _redoStack = new Stack<IEditorCommand>();
        
        // Executa um comando e o adiciona à pilha de desfazer
        public void ExecuteCommand(IEditorCommand cmd)
        {
            cmd.Execute();
            _undoStack.Push(cmd);
            _redoStack.Clear(); // Limpa redo ao fazer nova ação
        }

        public void Undo()
        {
            if (_undoStack.Count > 0)
            {
                var cmd = _undoStack.Pop();
                cmd.Undo();
                _redoStack.Push(cmd);
            }
        }

        public void Redo()
        {
            if (_redoStack.Count > 0)
            {
                var cmd = _redoStack.Pop();
                cmd.Execute();
                _undoStack.Push(cmd);
            }
        }

        public bool CanUndo => _undoStack.Count > 0;
        public bool CanRedo => _redoStack.Count > 0;
    }
}
