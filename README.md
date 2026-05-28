# RubyCube2

Console application that simulates Rubik's Cube rotations.

## Requirements

- Visual Studio 2022 or later
- .NET 6 SDK or newer

## Project Structure

```text
RubyCube2
├── Program.cs
├── Cube.cs
├── CubeColor.cs
├── Move.cs
├── Axis.cs
├── Sticker.cs
├── Vector3Int.cs
└── CubePrinter.cs

RubyCube2.Tests
├── CubeRotationTests.cs
└── CubeTestHelper.cs
```

## How to Run

Open the solution in Visual Studio.

Set `RubyCube2` as startup project.

Run:

```bash
dotnet run --project RubyCube2
```

The application creates a solved cube and executes:

```text
F R' U B' L D'
```

Then prints the final cube state.

## How Moves Work

Moves are executed using:

```csharp
cube.ApplyMove(Move.F);
cube.ApplyMove(Move.RPrime);
cube.ApplyMove(Move.U);
cube.ApplyMove(Move.BPrime);
cube.ApplyMove(Move.L);
cube.ApplyMove(Move.DPrime);
```

Move execution is implemented inside:

```text
Cube.cs
```

`ApplyMove()` maps moves to layer rotations.

Example:

```csharp
case Move.F:
    RotateLayer(Axis.Z, 1, -1);
    break;

case Move.FPrime:
    RotateLayer(Axis.Z, 1, 1);
    break;
```

Move mapping:

```text
F       Front clockwise
FPrime  Front counter-clockwise

R       Right clockwise
RPrime  Right counter-clockwise

U       Up clockwise
UPrime  Up counter-clockwise

B       Back clockwise
BPrime  Back counter-clockwise

L       Left clockwise
LPrime  Left counter-clockwise

D       Down clockwise
DPrime  Down counter-clockwise
```

Every move eventually calls:

```csharp
RotateLayer(axis, layer, direction)
```

which rotates all stickers belonging to the selected layer.

## How to Test

Run all tests:

```bash
dotnet test
```

Covered tests:

- 4 clockwise rotations return to initial state
- 4 counter-clockwise rotations return to initial state
- move + inverse move returns to solved state
- combined moves and reverse sequence validation

## Cube Orientation

```text
Up    = White
Down  = Yellow
Front = Green
Back  = Blue
Right = Red
Left  = Orange
```
