using System;
using System.Collections.Generic;
using System.Linq;

namespace CatanMinimax
{
    public class GameLogic
    {
        private readonly Dictionary<ResourceType, Dictionary<ResourceType, int>> tradeRatios = new()
        {
            { ResourceType.Wood, new Dictionary<ResourceType, int>() },
            { ResourceType.Brick, new Dictionary<ResourceType, int>() },
            { ResourceType.Ore, new Dictionary<ResourceType, int>() },
            { ResourceType.Wheat, new Dictionary<ResourceType, int>() },
            { ResourceType.Sheep, new Dictionary<ResourceType, int>() }
        };

        public GameLogic()
        {
            // Initialize standard 4:1 trade ratios
            foreach (ResourceType resource in Enum.GetValues(typeof(ResourceType)))
            {
                if (resource != ResourceType.Desert)
                {
                    foreach (ResourceType otherResource in Enum.GetValues(typeof(ResourceType)))
                    {
                        if (otherResource != resource && otherResource != ResourceType.Desert)
                        {
                            tradeRatios[resource][otherResource] = 4;
                        }
                    }
                }
            }
        }

        public bool CanBuildSettlement(GameState state, int playerId, int cornerId)
        {
            var corner = state.Corners.FirstOrDefault(c => c.Id == cornerId);
            if (corner == null || corner.OwnerId != -1 || corner.IsBlocked)
                return false;

            // During setup, players get settlements for free
            if (state.Phase == GamePhase.Setup)
            {
                var player = state.Players[playerId];
                return player.UnusedSettlements > 0 && CanPlaceSettlementAtCorner(state, cornerId);
            }

            // During main game, normal resource costs apply
            var playerMain = state.Players[playerId];
            return playerMain.Resources[ResourceType.Wood] >= 1 &&
                   playerMain.Resources[ResourceType.Brick] >= 1 &&
                   playerMain.Resources[ResourceType.Wheat] >= 1 &&
                   playerMain.Resources[ResourceType.Sheep] >= 1 &&
                   playerMain.UnusedSettlements > 0;
        }

        private bool CanPlaceSettlementAtCorner(GameState state, int cornerId)
        {
            // Check distance rules - settlements must be at least 2 corners away from others
            var corner = state.Corners.First(c => c.Id == cornerId);

            foreach (var otherCorner in state.Corners)
            {
                if (otherCorner.OwnerId != -1 && otherCorner.Id != cornerId)
                {
                    // In a real implementation, you'd check actual distance between corners
                    // For now, simplified check
                    if (Math.Abs(otherCorner.Id - cornerId) < 2)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public bool BuildSettlement(GameState state, int playerId, int cornerId)
        {
            if (!CanBuildSettlement(state, playerId, cornerId))
                return false;

            var corner = state.Corners.First(c => c.Id == cornerId);
            var player = state.Players[playerId];

            // During setup, no resources are consumed
            if (state.Phase == GamePhase.MainGame)
            {
                // Consume resources only during main game
                player.Resources[ResourceType.Wood]--;
                player.Resources[ResourceType.Brick]--;
                player.Resources[ResourceType.Wheat]--;
                player.Resources[ResourceType.Sheep]--;
            }

            player.UnusedSettlements--;

            // Place settlement
            corner.Building = BuildingType.Settlement;
            corner.OwnerId = playerId;

            // Award victory points
            player.VictoryPoints++;

            // Distribute resources from adjacent hexes (during setup and main game)
            DistributeSetupResources(state, playerId, cornerId);

            // Check for longest road (simplified)
            CheckLongestRoad(state, playerId);

            return true;
        }

        private void DistributeSetupResources(GameState state, int playerId, int cornerId)
        {
            // Find adjacent hexes and give resources to player
            // This is a simplified implementation
            var adjacentHexes = GetAdjacentHexesForCorner(cornerId);

            foreach (var hex in adjacentHexes)
            {
                if (hex.Resource != ResourceType.Desert && hex.Number != 0)
                {
                    var player = state.Players[playerId];
                    player.Resources[hex.Resource]++;
                }
            }
        }

        private List<HexTile> GetAdjacentHexesForCorner(int cornerId)
        {
            // Simplified - in reality this would map corners to their adjacent hexes
            var hexes = new List<HexTile>();
            // Placeholder implementation
            return hexes;
        }

        public bool CanBuildCity(GameState state, int playerId, int cornerId)
        {
            var corner = state.Corners.FirstOrDefault(c => c.Id == cornerId);
            if (corner == null || corner.OwnerId != playerId || corner.Building != BuildingType.Settlement)
                return false;

            var player = state.Players[playerId];
            return player.Resources[ResourceType.Wheat] >= 2 &&
                   player.Resources[ResourceType.Ore] >= 3 &&
                   player.UnusedCities > 0;
        }

        public bool BuildCity(GameState state, int playerId, int cornerId)
        {
            if (!CanBuildCity(state, playerId, cornerId))
                return false;

            var corner = state.Corners.First(c => c.Id == cornerId);
            var player = state.Players[playerId];

            // Consume resources
            player.Resources[ResourceType.Wheat] -= 2;
            player.Resources[ResourceType.Ore] -= 3;
            player.UnusedCities--;

            // Upgrade settlement to city
            corner.Building = BuildingType.City;

            // Award additional victory point (settlement gives 1, city gives 2 total)
            player.VictoryPoints++;

            return true;
        }

        public bool CanBuildRoad(GameState state, int playerId, int edgeId)
        {
            var edge = state.Edges.FirstOrDefault(e => e.Id == edgeId);
            if (edge == null || edge.OwnerId != -1)
                return false;

            // During setup, roads are free
            if (state.Phase == GamePhase.Setup)
            {
                var player = state.Players[playerId];
                return player.UnusedRoads > 0 && CanPlaceRoadAtEdge(state, playerId, edgeId);
            }

            // During main game, normal resource costs apply
            var playerMain = state.Players[playerId];
            return playerMain.Resources[ResourceType.Wood] >= 1 &&
                   playerMain.Resources[ResourceType.Brick] >= 1 &&
                   playerMain.UnusedRoads > 0;
        }

        private bool CanPlaceRoadAtEdge(GameState state, int playerId, int edgeId)
        {
            // Check if the road is connected to one of the player's settlements
            var edge = state.Edges.First(e => e.Id == edgeId);

            // In a real implementation, you'd check if the edge is adjacent to player's buildings
            // For now, simplified check
            return true;
        }

        public bool BuildRoad(GameState state, int playerId, int edgeId)
        {
            if (!CanBuildRoad(state, playerId, edgeId))
                return false;

            var edge = state.Edges.First(e => e.Id == edgeId);
            var player = state.Players[playerId];

            // During setup, no resources are consumed
            if (state.Phase == GamePhase.MainGame)
            {
                // Consume resources only during main game
                player.Resources[ResourceType.Wood]--;
                player.Resources[ResourceType.Brick]--;
            }

            player.UnusedRoads--;

            // Place road
            edge.Building = BuildingType.Road;
            edge.OwnerId = playerId;

            // Check for longest road
            CheckLongestRoad(state, playerId);

            return true;
        }

        public bool CanRollDice(GameState state, int playerId)
        {
            return state.CurrentPlayerId == playerId && !state.HasRolledDice;
        }

        public (int, int) RollDice()
        {
            Random random = new Random();
            int die1 = random.Next(1, 7);
            int die2 = random.Next(1, 7);
            return (die1, die2);
        }

        public void ProcessDiceRoll(GameState state, int roll)
        {
            state.LastDiceRoll = roll;
            state.HasRolledDice = true;

            // Distribute resources to all players
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    if (state.Board[i, j] != null && state.Board[i, j].Number == roll && !state.Board[i, j].HasRobber)
                    {
                        DistributeResourcesFromHex(state, i, j);
                    }
                }
            }

            // Handle robber if 7 is rolled
            if (roll == 7)
            {
                ActivateRobber(state);
            }
        }

        private void DistributeResourcesFromHex(GameState state, int hexI, int hexJ)
        {
            var hex = state.Board[hexI, hexJ];
            if (hex.Resource == ResourceType.Desert) return;

            // Find all corners adjacent to this hex and distribute resources
            var adjacentCorners = GetAdjacentCorners(hexI, hexJ);

            foreach (var corner in adjacentCorners)
            {
                if (corner.OwnerId != -1 && corner.Building.HasValue)
                {
                    var player = state.Players[corner.OwnerId];
                    int resourceCount = corner.Building == BuildingType.City ? 2 : 1;
                    player.Resources[hex.Resource] += resourceCount;
                }
            }
        }

        private List<Corner> GetAdjacentCorners(int hexI, int hexJ)
        {
            // This is a simplified implementation
            // In a real implementation, you'd need proper hexagonal coordinate system
            var corners = new List<Corner>();

            // This would need to be implemented based on the actual board layout
            // For now, returning empty list as placeholder
            return corners;
        }

        private void ActivateRobber(GameState state)
        {
            // Move robber to a new hex
            // Steal random card from another player who has a settlement/city adjacent to the robber's hex

            // For now, simplified implementation
            Console.WriteLine("Robber activated - implement robber logic");
        }

        public bool CanBuyDevelopmentCard(GameState state, int playerId)
        {
            var player = state.Players[playerId];
            return player.Resources[ResourceType.Wheat] >= 1 &&
                   player.Resources[ResourceType.Ore] >= 1 &&
                   player.Resources[ResourceType.Sheep] >= 1;
        }

        public DevelopmentCardType BuyDevelopmentCard(GameState state, int playerId)
        {
            if (!CanBuyDevelopmentCard(state, playerId))
                throw new InvalidOperationException("Cannot buy development card");

            var player = state.Players[playerId];

            // Consume resources
            player.Resources[ResourceType.Wheat]--;
            player.Resources[ResourceType.Ore]--;
            player.Resources[ResourceType.Sheep]--;

            // Draw random development card (simplified)
            var cardTypes = Enum.GetValues(typeof(DevelopmentCardType));
            var randomCard = (DevelopmentCardType)cardTypes.GetValue(new Random().Next(cardTypes.Length));

            player.DevelopmentCards.Add(randomCard);

            // Check for largest army
            if (randomCard == DevelopmentCardType.Knight)
            {
                player.KnightsPlayed++;
                CheckLargestArmy(state, playerId);
            }

            return randomCard;
        }

        public bool CanTradeWithBank(GameState state, int playerId, ResourceType give, ResourceType get)
        {
            var player = state.Players[playerId];
            int ratio = tradeRatios[give][get];
            return player.Resources[give] >= ratio;
        }

        public bool TradeWithBank(GameState state, int playerId, ResourceType give, ResourceType get)
        {
            if (!CanTradeWithBank(state, playerId, give, get))
                return false;

            var player = state.Players[playerId];
            int ratio = tradeRatios[give][get];

            player.Resources[give] -= ratio;
            player.Resources[get]++;

            return true;
        }

        public bool CanPlayKnight(GameState state, int playerId)
        {
            var player = state.Players[playerId];
            return player.DevelopmentCards.Contains(DevelopmentCardType.Knight);
        }

        public bool PlayKnight(GameState state, int playerId)
        {
            if (!CanPlayKnight(state, playerId))
                return false;

            var player = state.Players[playerId];
            player.DevelopmentCards.Remove(DevelopmentCardType.Knight);
            player.KnightsPlayed++;

            CheckLargestArmy(state, playerId);

            // Allow moving the robber
            return true;
        }

        private void CheckLongestRoad(GameState state, int playerId)
        {
            // Simplified implementation - in reality this would calculate the longest road
            if (state.Players[playerId].UnusedRoads <= 10) // Arbitrary condition
            {
                state.LongestRoadOwner = playerId;
                state.Players[playerId].VictoryPoints += 2;
            }
        }

        private void CheckLargestArmy(GameState state, int playerId)
        {
            var player = state.Players[playerId];
            if (player.KnightsPlayed >= 3)
            {
                if (state.LargestArmyOwner != -1)
                {
                    state.Players[state.LargestArmyOwner].VictoryPoints -= 2;
                }
                state.LargestArmyOwner = playerId;
                player.VictoryPoints += 2;
            }
        }

        public void NextTurn(GameState state)
        {
            state.CurrentPlayerId = (state.CurrentPlayerId + 1) % state.Players.Count;
            state.HasRolledDice = false;
            state.TurnNumber++;

            if (state.CurrentPlayerId == 0)
            {
                // New round started
            }
        }

        public List<GameMove> GetPossibleMoves(GameState state, int playerId)
        {
            var moves = new List<GameMove>();

            if (state.Phase == GamePhase.Setup)
            {
                // Setup phase moves
                switch (state.SetupPhase)
                {
                    case SetupPhase.FirstSettlement:
                    case SetupPhase.SecondSettlement:
                        // Add settlement placement moves
                        for (int i = 0; i < state.Corners.Count; i++)
                        {
                            if (CanBuildSettlement(state, playerId, i))
                            {
                                var move = new GameMove("setup_settlement", playerId);
                                move.Parameters["corner_id"] = i;
                                moves.Add(move);
                            }
                        }
                        break;

                    case SetupPhase.FirstRoad:
                    case SetupPhase.SecondRoad:
                        // Add road placement moves
                        for (int i = 0; i < state.Edges.Count; i++)
                        {
                            if (CanBuildRoad(state, playerId, i))
                            {
                                var move = new GameMove("setup_road", playerId);
                                move.Parameters["edge_id"] = i;
                                moves.Add(move);
                            }
                        }
                        break;
                }
            }
            else if (state.Phase == GamePhase.MainGame)
            {
                // Main game moves
                // Building moves
                for (int i = 0; i < state.Corners.Count; i++)
                {
                    if (CanBuildSettlement(state, playerId, i))
                    {
                        var move = new GameMove("build_settlement", playerId);
                        move.Parameters["corner_id"] = i;
                        moves.Add(move);
                    }

                    if (CanBuildCity(state, playerId, i))
                    {
                        var move = new GameMove("build_city", playerId);
                        move.Parameters["corner_id"] = i;
                        moves.Add(move);
                    }
                }

                for (int i = 0; i < state.Edges.Count; i++)
                {
                    if (CanBuildRoad(state, playerId, i))
                    {
                        var move = new GameMove("build_road", playerId);
                        move.Parameters["edge_id"] = i;
                        moves.Add(move);
                    }
                }

                // Other moves
                if (CanBuyDevelopmentCard(state, playerId))
                {
                    moves.Add(new GameMove("buy_development_card", playerId));
                }

                if (CanRollDice(state, playerId))
                {
                    moves.Add(new GameMove("roll_dice", playerId));
                }

                if (CanPlayKnight(state, playerId))
                {
                    moves.Add(new GameMove("play_knight", playerId));
                }

                // Trading moves (simplified)
                foreach (ResourceType give in Enum.GetValues(typeof(ResourceType)))
                {
                    foreach (ResourceType get in Enum.GetValues(typeof(ResourceType)))
                    {
                        if (give != get && give != ResourceType.Desert && get != ResourceType.Desert)
                        {
                            if (CanTradeWithBank(state, playerId, give, get))
                            {
                                var move = new GameMove("trade_with_bank", playerId);
                                move.Parameters["give"] = give;
                                move.Parameters["get"] = get;
                                moves.Add(move);
                            }
                        }
                    }
                }
            }

            return moves;
        }
    }
}