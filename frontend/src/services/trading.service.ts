import api from './api';
import { ApiResponse, Portfolio, Trade, StockQuote, LeaderboardEntry } from '@/types';

export interface TradeRequest {
  symbol: string;
  quantity: number;
}

export interface TradeResponse {
  success: boolean;
  message: string;
  trade?: Trade;
}

export interface StockSearchResult {
  symbol: string;
  companyName: string;
  exchange: string;
}

export const tradingService = {
  getPortfolio: async (): Promise<Portfolio> => {
    const response = await api.get<ApiResponse<Portfolio>>('/trading/portfolio');
    return response.data.data!;
  },

  initializePortfolio: async (): Promise<Portfolio> => {
    const response = await api.post<ApiResponse<Portfolio>>('/trading/portfolio/initialize');
    return response.data.data!;
  },

  buyStock: async (data: TradeRequest): Promise<TradeResponse> => {
    const response = await api.post<ApiResponse<TradeResponse>>('/trading/buy', data);
    return response.data.data!;
  },

  sellStock: async (data: TradeRequest): Promise<TradeResponse> => {
    const response = await api.post<ApiResponse<TradeResponse>>('/trading/sell', data);
    return response.data.data!;
  },

  getTradeHistory: async (limit?: number): Promise<Trade[]> => {
    const url = limit ? `/trading/history?limit=${limit}` : '/trading/history';
    const response = await api.get<ApiResponse<Trade[]>>(url);
    return response.data.data!;
  },

  getLeaderboard: async (limit: number = 10): Promise<LeaderboardEntry[]> => {
    const response = await api.get<ApiResponse<LeaderboardEntry[]>>(`/trading/leaderboard?limit=${limit}`);
    return response.data.data!;
  },

  getStockQuote: async (symbol: string): Promise<StockQuote | null> => {
    try {
      const response = await api.get<ApiResponse<StockQuote>>(`/trading/quote/${symbol}`);
      return response.data.data!;
    } catch {
      return null;
    }
  },

  searchStocks: async (query: string): Promise<StockSearchResult[]> => {
    const response = await api.get<ApiResponse<StockSearchResult[]>>(`/trading/search?query=${query}`);
    return response.data.data!;
  },

  resetPortfolio: async (): Promise<void> => {
    await api.post('/trading/portfolio/reset');
  },
};
