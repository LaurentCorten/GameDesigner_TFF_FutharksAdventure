using System.Runtime.CompilerServices;

// Gives the test assembly access to the Core's "internal" members
// (e.g. the DistanceMap constructor). The name must match the test asmdef name exactly.
[assembly: InternalsVisibleTo("FutharksAdventure.Tests")]