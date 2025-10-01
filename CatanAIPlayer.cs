using System;
using System.Linq;

namespace CatanMinimax
{
    public class CatanAIPlayer
    {
        private readonly int playerId;
        private readonly MinimaxAI minimaxAI;
        private readonly GameLogic gameLogic;

        public string Name { get; set; }
        public int PlayerId => playerId;

        public CatanAIPlayer(int playerId, string name = "AI Player", int maxDepth = 3)
        {
            this.playerId = playerId;
            this.Name = name;
            this.minimaxAI = new MinimaxAI(maxDepth);
            this.gameLogic = new GameLogic();
        }

        public GameMove GetBestMove(GameState state)
        {
            Console.WriteLine($"{Name} is calculating the best move...");

            var bestMove = minimaxAI.GetBestMove(state, playerId);

            if (bestMove != null)
            {
                Console.WriteLine($"{Name} chose move: {bestMove.MoveType}");
                if (bestMove.Parameters.ContainsKey("corner_id"))
                    Console.WriteLine($"  Corner ID: {bestMove.Parameters["corner_id"]}");
                if (bestMove.Parameters.ContainsKey("edge_id"))
                    Console.WriteLine($"  Edge ID: {bestMove.Parameters["edge_id"]}");
            }
            else
            {
                Console.WriteLine($"{Name} could not find a valid move!");
            }

            return bestMove;
        }

        public void MakeMove(GameState state, GameMove move)
        {
            if (move == null)
            {
                Console.WriteLine($"{Name} has no move to make");
                gameLogic.NextTurn(state);
                return;
            }

            Console.WriteLine($"\n{Name} is making move: {move.MoveType}");

            bool moveSuccessful = false;

            switch (move.MoveType)
            {
                case "setup_settlement":
                    if (move.Parameters.ContainsKey("corner_id"))
                    {
                        int cornerId = (int)move.Parameters["corner_id"];
                        moveSuccessful = gameLogic.BuildSettlement(state, playerId, cornerId);
                        if (moveSuccessful)
                        {
                            Console.WriteLine($"  Placed settlement during setup");
                            state.AdvanceSetupPhase();
                        }
                    }
                    break;

                case "setup_road":
                    if (move.Parameters.ContainsKey("edge_id"))
                    {
                        int edgeId = (int)move.Parameters["edge_id"];
                        moveSuccessful = gameLogic.BuildRoad(state, playerId, edgeId);
                        if (moveSuccessful)
                        {
                            Console.WriteLine($"  Placed road during setup");
                            state.AdvanceSetupPhase();
                        }
                    }
                    break;

                case "build_settlement":
                    if (move.Parameters.ContainsKey("corner_id"))
                    {
                        int cornerId = (int)move.Parameters["corner_id"];
                        moveSuccessful = gameLogic.BuildSettlement(state, playerId, cornerId);
                    }
                    break;

                case "build_city":
                    if (move.Parameters.ContainsKey("corner_id"))
                    {
                        int cornerId = (int)move.Parameters["corner_id"];
                        moveSuccessful = gameLogic.BuildCity(state, playerId, cornerId);
                    }
                    break;

                case "build_road":
                    if (move.Parameters.ContainsKey("edge_id"))
                    {
                        int edgeId = (int)move.Parameters["edge_id"];
                        moveSuccessful = gameLogic.BuildRoad(state, playerId, edgeId);
                    }
                    break;

                case "buy_development_card":
                    try
                    {
                        var card = gameLogic.BuyDevelopmentCard(state, playerId);
                        moveSuccessful = true;
                        Console.WriteLine($"  Bought development card: {card}");
                    }
                    catch (InvalidOperationException)
                    {
                        moveSuccessful = false;
                    }
                    break;

                case "roll_dice":
                    if (gameLogic.CanRollDice(state, playerId))
                    {
                        var (die1, die2) = gameLogic.RollDice();
                        int roll = die1 + die2;
                        Console.WriteLine($"  Rolled: {die1} + {die2} = {roll}");
                        gameLogic.ProcessDiceRoll(state, roll);
                        moveSuccessful = true;
                    }
                    break;

                case "trade_with_bank":
                    if (move.Parameters.ContainsKey("give") && move.Parameters.ContainsKey("get"))
                    {
                        var give = (ResourceType)move.Parameters["give"];
                        var get = (ResourceType)move.Parameters["get"];
                        moveSuccessful = gameLogic.TradeWithBank(state, playerId, give, get);
                        if (moveSuccessful)
                        {
                            Console.WriteLine($"  Traded 4 {give} for 1 {get}");
                        }
                    }
                    break;

                case "play_knight":
                    moveSuccessful = gameLogic.PlayKnight(state, playerId);
                    if (moveSuccessful)
                    {
                        Console.WriteLine("  Played knight card");
                    }
                    break;

                default:
                    Console.WriteLine($"  Unknown move type: {move.MoveType}");
                    break;
            }

            if (moveSuccessful)
            {
                Console.WriteLine($"  Move successful!");
                PrintPlayerStatus(state);
            }
            else
            {
                Console.WriteLine($"  Move failed!");
            }

            // Move to next turn (simplified - in reality this would depend on game phase)
            if (move.MoveType != "roll_dice" && move.MoveType != "setup_settlement" && move.MoveType != "setup_road")
            {
                if (state.Phase == GamePhase.MainGame)
                {
                    gameLogic.NextTurn(state);
                }
            }
        }

        private void PrintPlayerStatus(GameState state)
        {
            var player = state.Players[playerId];
            Console.WriteLine($"  Victory Points: {player.VictoryPoints}");
            Console.WriteLine($"  Resources: {string.Join(", ", player.Resources.Where(r => r.Value > 0).Select(r => $"{r.Key}:{r.Value}"))}");
            Console.WriteLine($"  Development Cards: {player.DevelopmentCards.Count}");
            Console.WriteLine($"  Unused Buildings - Settlements: {player.UnusedSettlements}, Cities: {player.UnusedCities}, Roads: {player.UnusedRoads}");
        }

        public void PlayGame(GameState state)
        {
            Console.WriteLine($"\n=== Starting game with {Name} ===");

            int turnCount = 0;
            const int maxTurns = 50; // Prevent infinite games

            while (!state.IsGameOver() && turnCount < maxTurns)
            {
                if (state.CurrentPlayerId == playerId)
                {
                    Console.WriteLine($"\n--- Turn {turnCount + 1} - {Name}'s turn ---");

                    var move = GetBestMove(state);
                    MakeMove(state, move);
                }
                else
                {
                    // Other player's turn (simplified - just pass)
                    Console.WriteLine($"\n--- Turn {turnCount + 1} - Player {state.CurrentPlayerId}'s turn ---");
                    Console.WriteLine("Other player makes a move...");
                    gameLogic.NextTurn(state);
                }

                turnCount++;
            }

            if (state.IsGameOver())
            {
                int winner = state.GetWinner();
                Console.WriteLine($"\n=== Game Over! ===");
                Console.WriteLine($"Winner: {(winner == playerId ? Name : $"Player {winner}")}");
            }
            else
            {
                Console.WriteLine($"\n=== Game terminated after {maxTurns} turns ===");
            }
        }
    }
}