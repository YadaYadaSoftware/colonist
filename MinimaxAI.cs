using System;
using System.Collections.Generic;
using System.Linq;

namespace CatanMinimax
{
    public class MinimaxAI
    {
        private readonly GameLogic gameLogic;
        private readonly int maxDepth;

        public MinimaxAI(int maxDepth = 3)
        {
            this.gameLogic = new GameLogic();
            this.maxDepth = maxDepth;
        }

        // Main minimax function with alpha-beta pruning
        public GameMove GetBestMove(GameState state, int playerId)
        {
            var possibleMoves = gameLogic.GetPossibleMoves(state, playerId);

            if (!possibleMoves.Any())
                return null;

            GameMove bestMove = null;
            double bestValue = double.NegativeInfinity;

            foreach (var move in possibleMoves)
            {
                // Create a copy of the state and apply the move
                var stateCopy = DeepCopyState(state);
                ApplyMove(stateCopy, move);

                // Get the value of this move
                double value = Minimax(stateCopy, maxDepth - 1, false, playerId, double.NegativeInfinity, double.PositiveInfinity);

                if (value > bestValue)
                {
                    bestValue = value;
                    bestMove = move;
                }
            }

            return bestMove;
        }

        private double Minimax(GameState state, int depth, bool isMaximizing, int aiPlayerId, double alpha, double beta)
        {
            // Terminal conditions
            if (depth == 0 || state.IsGameOver())
            {
                return EvaluatePosition(state, aiPlayerId);
            }

            var currentPlayerId = GetCurrentPlayerForDepth(state, depth, aiPlayerId);

            if (isMaximizing)
            {
                double maxValue = double.NegativeInfinity;

                var possibleMoves = gameLogic.GetPossibleMoves(state, currentPlayerId);

                foreach (var move in possibleMoves)
                {
                    var stateCopy = DeepCopyState(state);
                    ApplyMove(stateCopy, move);

                    double value = Minimax(stateCopy, depth - 1, false, aiPlayerId, alpha, beta);
                    maxValue = Math.Max(maxValue, value);
                    alpha = Math.Max(alpha, value);

                    if (beta <= alpha)
                        break; // Alpha-beta pruning
                }

                return maxValue;
            }
            else
            {
                double minValue = double.PositiveInfinity;

                var possibleMoves = gameLogic.GetPossibleMoves(state, currentPlayerId);

                foreach (var move in possibleMoves)
                {
                    var stateCopy = DeepCopyState(state);
                    ApplyMove(stateCopy, move);

                    double value = Minimax(stateCopy, depth - 1, true, aiPlayerId, alpha, beta);
                    minValue = Math.Min(minValue, value);
                    beta = Math.Min(beta, value);

                    if (beta <= alpha)
                        break; // Alpha-beta pruning
                }

                return minValue;
            }
        }

        private int GetCurrentPlayerForDepth(GameState state, int depth, int aiPlayerId)
        {
            // This is a simplified approach - in reality you'd need to track whose turn it is
            // For now, we'll alternate between players
            int turnsElapsed = maxDepth - depth;
            return (aiPlayerId + turnsElapsed) % state.Players.Count;
        }

        // Evaluate a position from a player's perspective
        public double EvaluatePosition(GameState state, int playerId)
        {
            if (state.IsGameOver())
            {
                int winner = state.GetWinner();
                if (winner == playerId)
                    return 1000; // Win
                else
                    return -1000; // Loss
            }

            var player = state.Players[playerId];
            double score = 0;

            // Victory points (most important)
            score += player.VictoryPoints * 100;

            // Resources (weighted by usefulness)
            score += player.GetTotalResourceCount() * 2;

            // Development cards
            score += player.DevelopmentCards.Count * 15;

            // Buildings (settlements, cities, roads)
            score += player.UnusedSettlements * 20; // Potential for more points
            score += player.UnusedCities * 40; // High potential value
            score += (15 - player.UnusedRoads) * 5; // Roads built

            // Longest road bonus
            if (state.LongestRoadOwner == playerId)
                score += 20;

            // Largest army bonus
            if (state.LargestArmyOwner == playerId)
                score += 20;

            // Knights played (for largest army)
            score += player.KnightsPlayed * 10;

            // Resource diversity bonus (having different resource types is valuable)
            int resourceTypes = player.Resources.Count(r => r.Value > 0);
            score += resourceTypes * 10;

            // Penalty for having too many of one resource (inefficient)
            foreach (var resource in player.Resources)
            {
                if (resource.Value > 7)
                    score -= (resource.Value - 7) * 2;
            }

            // Position on board (simplified - in reality would evaluate board position)
            // For now, just give a small random bonus to avoid identical positions
            score += new Random().NextDouble() * 5;

            return score;
        }

        // Apply a move to a game state (simplified implementation)
        private void ApplyMove(GameState state, GameMove move)
        {
            bool shouldAdvanceTurn = true;

            switch (move.MoveType)
            {
                case "setup_settlement":
                    if (move.Parameters.ContainsKey("corner_id"))
                    {
                        int cornerId = (int)move.Parameters["corner_id"];
                        gameLogic.BuildSettlement(state, move.PlayerId, cornerId);
                        shouldAdvanceTurn = false;
                    }
                    break;

                case "setup_road":
                    if (move.Parameters.ContainsKey("edge_id"))
                    {
                        int edgeId = (int)move.Parameters["edge_id"];
                        gameLogic.BuildRoad(state, move.PlayerId, edgeId);
                        shouldAdvanceTurn = false;
                    }
                    break;

                case "build_settlement":
                    if (move.Parameters.ContainsKey("corner_id"))
                    {
                        int cornerId = (int)move.Parameters["corner_id"];
                        gameLogic.BuildSettlement(state, move.PlayerId, cornerId);
                    }
                    break;

                case "build_city":
                    if (move.Parameters.ContainsKey("corner_id"))
                    {
                        int cornerId = (int)move.Parameters["corner_id"];
                        gameLogic.BuildCity(state, move.PlayerId, cornerId);
                    }
                    break;

                case "build_road":
                    if (move.Parameters.ContainsKey("edge_id"))
                    {
                        int edgeId = (int)move.Parameters["edge_id"];
                        gameLogic.BuildRoad(state, move.PlayerId, edgeId);
                    }
                    break;

                case "buy_development_card":
                    gameLogic.BuyDevelopmentCard(state, move.PlayerId);
                    break;

                case "roll_dice":
                    var (die1, die2) = gameLogic.RollDice();
                    int roll = die1 + die2;
                    gameLogic.ProcessDiceRoll(state, roll);
                    shouldAdvanceTurn = false; // Don't advance turn after rolling dice
                    break;

                case "trade_with_bank":
                    if (move.Parameters.ContainsKey("give") && move.Parameters.ContainsKey("get"))
                    {
                        var give = (ResourceType)move.Parameters["give"];
                        var get = (ResourceType)move.Parameters["get"];
                        gameLogic.TradeWithBank(state, move.PlayerId, give, get);
                    }
                    break;

                case "play_knight":
                    gameLogic.PlayKnight(state, move.PlayerId);
                    break;
            }

            // Handle turn advancement
            if (shouldAdvanceTurn && state.Phase == GamePhase.MainGame)
            {
                gameLogic.NextTurn(state);
            }
            else if (shouldAdvanceTurn && state.Phase == GamePhase.Setup)
            {
                state.NextSetupTurn();
            }
        }

        // Deep copy a game state (simplified implementation)
        private GameState DeepCopyState(GameState original)
        {
            // This is a simplified deep copy - in a production system you'd want a more robust implementation
            var copy = new GameState(original.Players.Count)
            {
                CurrentPlayerId = original.CurrentPlayerId,
                Phase = original.Phase,
                TurnNumber = original.TurnNumber,
                LongestRoadOwner = original.LongestRoadOwner,
                LargestArmyOwner = original.LargestArmyOwner,
                HasRolledDice = original.HasRolledDice,
                LastDiceRoll = original.LastDiceRoll
            };

            // Copy board
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    if (original.Board[i, j] != null)
                    {
                        copy.Board[i, j] = new HexTile(original.Board[i, j].Resource, original.Board[i, j].Number)
                        {
                            HasRobber = original.Board[i, j].HasRobber
                        };
                    }
                }
            }

            // Copy players (simplified)
            for (int i = 0; i < original.Players.Count; i++)
            {
                var originalPlayer = original.Players[i];
                var copyPlayer = copy.Players[i];

                copyPlayer.Resources = new Dictionary<ResourceType, int>(originalPlayer.Resources);
                copyPlayer.DevelopmentCards = new List<DevelopmentCardType>(originalPlayer.DevelopmentCards);
                copyPlayer.KnightsPlayed = originalPlayer.KnightsPlayed;
                copyPlayer.VictoryPoints = originalPlayer.VictoryPoints;
                copyPlayer.UnusedRoads = originalPlayer.UnusedRoads;
                copyPlayer.UnusedSettlements = originalPlayer.UnusedSettlements;
                copyPlayer.UnusedCities = originalPlayer.UnusedCities;
            }

            return copy;
        }

        // Get all possible moves for a player (helper method)
        private List<GameMove> GetAllPossibleMoves(GameState state, int playerId)
        {
            return gameLogic.GetPossibleMoves(state, playerId);
        }
    }
}