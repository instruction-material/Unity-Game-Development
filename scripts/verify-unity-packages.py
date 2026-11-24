"""Check that the Unity package lock covers all direct and transitive dependencies."""
import json
import sys
from collections import deque
from pathlib import Path


def verify(directory):
    def dependencies(filename):
        return json.loads((directory / filename).read_text())["dependencies"]

    manifest = dependencies("manifest.json")
    locked = dependencies("packages-lock.json")
    queue = deque((name, 0) for name in manifest)
    visited = set()
    while queue:
        name, depth = queue.popleft()
        if name in visited:
            continue
        visited.add(name)
        record = locked.get(name)
        if record is None or record.get("depth") != depth:
            raise ValueError(f"{name}: missing or incorrect dependency depth {depth}")
        if name in manifest and record["version"] != manifest[name]:
            raise ValueError(f"{name}: manifest and locked version differ")
        for child in record["dependencies"]:
            queue.append((child, depth + 1))
    if visited != set(locked):
        raise ValueError(f"Unreachable package records: {sorted(set(locked) - visited)}")


if __name__ == "__main__":
    verify(Path(sys.argv[1]))
