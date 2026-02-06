import { createSlice, createAsyncThunk } from '@reduxjs/toolkit';
import { Portfolio, Trade, LeaderboardEntry } from '@/types';
import { tradingService, TradeRequest, TradeResponse } from '@/services/trading.service';

interface TradingState {
  portfolio: Portfolio | null;
  trades: Trade[];
  leaderboard: LeaderboardEntry[];
  isLoading: boolean;
  error: string | null;
}

const initialState: TradingState = {
  portfolio: null,
  trades: [],
  leaderboard: [],
  isLoading: false,
  error: null,
};

export const fetchPortfolio = createAsyncThunk<Portfolio>(
  'trading/fetchPortfolio',
  async (_, { rejectWithValue }) => {
    try {
      return await tradingService.getPortfolio();
    } catch (error: unknown) {
      const err = error as { response?: { data?: { message?: string } } };
      return rejectWithValue(err.response?.data?.message || 'Failed to fetch portfolio');
    }
  }
);

export const initializePortfolio = createAsyncThunk<Portfolio>(
  'trading/initializePortfolio',
  async (_, { rejectWithValue }) => {
    try {
      return await tradingService.initializePortfolio();
    } catch (error: unknown) {
      const err = error as { response?: { data?: { message?: string } } };
      return rejectWithValue(err.response?.data?.message || 'Failed to initialize portfolio');
    }
  }
);

export const buyStock = createAsyncThunk<TradeResponse, TradeRequest>(
  'trading/buyStock',
  async (data, { rejectWithValue }) => {
    try {
      return await tradingService.buyStock(data);
    } catch (error: unknown) {
      const err = error as { response?: { data?: { message?: string } } };
      return rejectWithValue(err.response?.data?.message || 'Failed to buy stock');
    }
  }
);

export const sellStock = createAsyncThunk<TradeResponse, TradeRequest>(
  'trading/sellStock',
  async (data, { rejectWithValue }) => {
    try {
      return await tradingService.sellStock(data);
    } catch (error: unknown) {
      const err = error as { response?: { data?: { message?: string } } };
      return rejectWithValue(err.response?.data?.message || 'Failed to sell stock');
    }
  }
);

export const fetchTradeHistory = createAsyncThunk<Trade[], number | undefined>(
  'trading/fetchTradeHistory',
  async (limit, { rejectWithValue }) => {
    try {
      return await tradingService.getTradeHistory(limit);
    } catch (error: unknown) {
      const err = error as { response?: { data?: { message?: string } } };
      return rejectWithValue(err.response?.data?.message || 'Failed to fetch trade history');
    }
  }
);

export const fetchLeaderboard = createAsyncThunk<LeaderboardEntry[], number>(
  'trading/fetchLeaderboard',
  async (limit, { rejectWithValue }) => {
    try {
      return await tradingService.getLeaderboard(limit);
    } catch (error: unknown) {
      const err = error as { response?: { data?: { message?: string } } };
      return rejectWithValue(err.response?.data?.message || 'Failed to fetch leaderboard');
    }
  }
);

const tradingSlice = createSlice({
  name: 'trading',
  initialState,
  reducers: {
    clearError: (state) => {
      state.error = null;
    },
  },
  extraReducers: (builder) => {
    builder
      // Fetch portfolio
      .addCase(fetchPortfolio.pending, (state) => {
        state.isLoading = true;
        state.error = null;
      })
      .addCase(fetchPortfolio.fulfilled, (state, action) => {
        state.isLoading = false;
        state.portfolio = action.payload;
      })
      .addCase(fetchPortfolio.rejected, (state, action) => {
        state.isLoading = false;
        state.error = action.payload as string;
      })
      // Initialize portfolio
      .addCase(initializePortfolio.fulfilled, (state, action) => {
        state.portfolio = action.payload;
      })
      // Buy/Sell stock
      .addCase(buyStock.fulfilled, (state, action) => {
        if (action.payload.trade) {
          state.trades.unshift(action.payload.trade);
        }
      })
      .addCase(sellStock.fulfilled, (state, action) => {
        if (action.payload.trade) {
          state.trades.unshift(action.payload.trade);
        }
      })
      // Fetch trade history
      .addCase(fetchTradeHistory.fulfilled, (state, action) => {
        state.trades = action.payload;
      })
      // Fetch leaderboard
      .addCase(fetchLeaderboard.fulfilled, (state, action) => {
        state.leaderboard = action.payload;
      });
  },
});

export const { clearError } = tradingSlice.actions;
export default tradingSlice.reducer;
