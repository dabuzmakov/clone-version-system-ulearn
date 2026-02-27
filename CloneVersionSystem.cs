using System.Collections.Generic;

namespace Clones;

public class CloneVersionSystem : ICloneVersionSystem
{
    private readonly List<Clone> _clones = new() { new Clone(1) };
    public string Execute(string query)
    {
        var command = query.Split();

        var action = command[0];
        var requiredId = int.Parse(command[1]);
        var programNumber = command.Length > 2 ? int.Parse(command[2]) : 0;

        var clone = _clones[requiredId - 1];

        return command[0] switch
        {
            "learn" => clone.Learn(programNumber),
            "rollback" => clone.Rollback(),
            "relearn" => clone.Relearn(),
            "clone" => clone.Copy(_clones),
            "check" => clone.Check(),
            _ => null,
        };
    }
}