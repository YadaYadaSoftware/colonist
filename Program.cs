// Catan Minimax AI Demo Application
using System;
using System.Collections.Generic;

namespace CatanMinimax
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Catan Minimax AI Demo ===");
            Console.WriteLine("This application demonstrates an AI player using minimax algorithm for The Settlers of Catan");
            Console.WriteLine();

            // Create a game state
            var gameState = new GameState(numberOfPlayers: 2); // 2 players for demo

            // Create AI players
            var aiPlayer1 = new CatanAIPlayer(0, "AI Player 1", maxDepth: 2);
            var aiPlayer2 = new CatanAIPlayer(1, "AI Player 2", maxDepth: 2);

            Console.WriteLine("Initial game state:");
            PrintGameState(gameState);

            // Demo: Let both AI players make moves during setup
            Console.WriteLine("\n=== Demo: Both AI Players Making Setup Moves ===");
            for (int i = 0; i < 6 && !gameState.IsGameOver() && !gameState.IsSetupComplete(); i++)
            {
                Console.WriteLine($"\n--- Setup Move {i + 1} ---");

                if (gameState.CurrentPlayerId == 0)
                {
                    Console.WriteLine($"AI Player 1 ({gameState.CurrentPlayerId}) is making a move...");
                    var move = aiPlayer1.GetBestMove(gameState);
                    aiPlayer1.MakeMove(gameState, move);
                }
                else
                {
                    Console.WriteLine($"AI Player 2 ({gameState.CurrentPlayerId}) is making a move...");
                    var move = aiPlayer2.GetBestMove(gameState);
                    aiPlayer2.MakeMove(gameState, move);
                }

                Console.WriteLine("\nCurrent game state:");
                PrintGameState(gameState);
            }

            // Full game simulation
            Console.WriteLine("\n=== Full Game Simulation ===");
            Console.WriteLine("Starting full two-player AI game simulation...");

            var fullGameState = new GameState(numberOfPlayers: 2);

            // Two-player game loop
            int turnCount = 0;
            const int maxTurns = 20; // Reduced for demo purposes

            while (!fullGameState.IsGameOver() && turnCount < maxTurns)
            {
                if (fullGameState.CurrentPlayerId == 0)
                {
                    Console.WriteLine($"\n--- Turn {turnCount + 1} - AI Player 1's turn ---");
                    var move = aiPlayer1.GetBestMove(fullGameState);
                    aiPlayer1.MakeMove(fullGameState, move);
                }
                else
                {
                    Console.WriteLine($"\n--- Turn {turnCount + 1} - AI Player 2's turn ---");
                    var move = aiPlayer2.GetBestMove(fullGameState);
                    aiPlayer2.MakeMove(fullGameState, move);
                }

                turnCount++;

                // Print game state every few turns
                if (turnCount % 5 == 0)
                {
                    Console.WriteLine("\nCurrent game state:");
                    PrintGameState(fullGameState);
                }
            }

            Console.WriteLine("\n=== Demo Complete ===");
            Console.WriteLine("The AI players have demonstrated basic Catan gameplay with minimax decision making.");
            Console.WriteLine("In a full implementation, you would need:");
            Console.WriteLine("- Complete board representation with proper hexagonal coordinates");
            Console.WriteLine("- More sophisticated move generation and validation");
            Console.WriteLine("- Better position evaluation heuristics");
            Console.WriteLine("- Proper game phase handling (setup phase, main game, etc.)");
            Console.WriteLine("- Development card effects implementation");
            Console.WriteLine("- Trading with other players");
            Console.WriteLine("- More accurate victory condition checking");
        }

        static void PrintGameState(GameState state)
        {
            Console.WriteLine($"Current Player: {state.CurrentPlayerId}");
            Console.WriteLine($"Turn: {state.TurnNumber}");
            Console.WriteLine($"Game Phase: {state.Phase}");
            if (state.Phase == GamePhase.Setup)
            {
                Console.WriteLine($"Setup Phase: {state.SetupPhase}");
                Console.WriteLine($"Setup Order: {(state.SetupForwardOrder ? "Forward" : "Reverse")}");
            }
            Console.WriteLine($"Longest Road Owner: {state.LongestRoadOwner}");
            Console.WriteLine($"Largest Army Owner: {state.LargestArmyOwner}");
            Console.WriteLine($"Last Dice Roll: {state.LastDiceRoll}");

            Console.WriteLine("\nPlayers:");
            for (int i = 0; i < state.Players.Count; i++)
            {
                var player = state.Players[i];
                Console.WriteLine($"  Player {i}:");
                Console.WriteLine($"    Victory Points: {player.VictoryPoints}");
                Console.WriteLine($"    Resources: {player.GetTotalResourceCount()} total");
                Console.WriteLine($"      {string.Join(", ", player.Resources.Where(r => r.Value > 0).Select(r => $"{r.Key}:{r.Value}"))}");
                Console.WriteLine($"    Development Cards: {player.DevelopmentCards.Count}");
                Console.WriteLine($"    Knights Played: {player.KnightsPlayed}");
                Console.WriteLine($"    Unused Buildings - Roads: {player.UnusedRoads}, Settlements: {player.UnusedSettlements}, Cities: {player.UnusedCities}");
            }

            if (state.IsGameOver())
            {
                Console.WriteLine($"\nGAME OVER! Winner: Player {state.GetWinner()}");
            }
        }

        static void DemonstrateMinimax()
        {
            Console.WriteLine("\n=== Minimax Algorithm Demonstration ===");
            var gameState = new GameState(numberOfPlayers: 2);
            var minimaxAI = new MinimaxAI(maxDepth: 2);

            Console.WriteLine("Evaluating position for Player 0...");
            double evaluation = minimaxAI.EvaluatePosition(gameState, 0);
            Console.WriteLine($"Position evaluation: {evaluation:F2}");

            Console.WriteLine("\nGetting best move for Player 0...");
            var bestMove = minimaxAI.GetBestMove(gameState, 0);

            if (bestMove != null)
            {
                Console.WriteLine($"Best move: {bestMove.MoveType}");
            }
            else
            {
                Console.WriteLine("No valid moves found");
            }
        }
    }
}
