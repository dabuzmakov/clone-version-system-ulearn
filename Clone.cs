using System.Collections.Generic;

namespace Clones
{
    public class Clone
    {
        public int Id { get; }

        private MyImmutableStack<int> _learnedSkills = new();

        private MyImmutableStack<int> _cancelledSkills = new();

        public Clone(int id)
            => Id = id;

        public Clone(
            int id,
            MyImmutableStack<int> learned,
            MyImmutableStack<int> cancelled)
        {
            Id = id;
            _learnedSkills = learned;
            _cancelledSkills = cancelled;
        }

        public string Learn(int program)
        {
            _cancelledSkills = new MyImmutableStack<int>();
            _learnedSkills = _learnedSkills.Push(program);
            return null;
        }

        public string Rollback()
        {
            if (!_learnedSkills.IsEmpty)
            {
                var skill = _learnedSkills.Peek();
                _cancelledSkills = _cancelledSkills.Push(skill);
                _learnedSkills = _learnedSkills.Pop();
            }

            return null;
        }

        public string Relearn()
        {
            if (!_cancelledSkills.IsEmpty)
            {
                var skill = _cancelledSkills.Peek();
                _learnedSkills = _learnedSkills.Push(skill);
                _cancelledSkills = _cancelledSkills.Pop();
            }

            return null;
        }

        public string Copy(List<Clone> clones)
        {
            var newId = clones.Count + 1;
            var newClone = new Clone(newId, _learnedSkills, _cancelledSkills);
            clones.Add(newClone);

            return null;
        }

        public string Check()
            => _learnedSkills.IsEmpty ? "basic" : _learnedSkills.Peek().ToString();
    }
}
