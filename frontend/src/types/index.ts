// User types
export enum UserRole {
  Student = 0,
  Instructor = 1,
  Admin = 2
}

export enum SubscriptionTier {
  Free = 0,
  Basic = 1,
  Premium = 2
}

export interface User {
  id: number;
  email: string;
  fullName: string;
  phone?: string;
  role: UserRole;
  subscriptionTier: SubscriptionTier;
  subscriptionExpiry?: string;
  isActive: boolean;
  emailVerified: boolean;
  profileImageUrl?: string;
  createdAt: string;
}

export interface AuthResponse {
  userId: number;
  email: string;
  fullName: string;
  role: UserRole;
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
}

// Course types
export enum CourseLevel {
  Beginner = 0,
  Intermediate = 1,
  Advanced = 2
}

export interface Course {
  id: number;
  title: string;
  description?: string;
  thumbnailUrl?: string;
  instructorId: number;
  instructorName: string;
  category?: string;
  level: CourseLevel;
  price: number;
  durationHours: number;
  isPublished: boolean;
  whatYouWillLearn?: string;
  requirements?: string;
  totalModules: number;
  totalLessons: number;
  enrollmentCount: number;
  createdAt: string;
}

export interface CourseDetail extends Course {
  modules: Module[];
}

export interface Module {
  id: number;
  courseId: number;
  title: string;
  description?: string;
  sequenceOrder: number;
  lessons: Lesson[];
}

export interface Lesson {
  id: number;
  moduleId: number;
  title: string;
  videoUrl?: string;
  content?: string;
  durationMinutes: number;
  sequenceOrder: number;
  isPreview: boolean;
  resourcesUrl?: string;
  hasQuiz: boolean;
}

// Enrollment types
export interface Enrollment {
  id: number;
  userId: number;
  courseId: number;
  courseTitle: string;
  courseThumbnail?: string;
  instructorName: string;
  enrolledDate: string;
  progressPercentage: number;
  isCompleted: boolean;
  completedDate?: string;
  totalLessons: number;
  completedLessons: number;
}

export interface UserProgress {
  id: number;
  userId: number;
  lessonId: number;
  lessonTitle: string;
  isCompleted: boolean;
  lastPositionSeconds: number;
  lastAccessed: string;
}

export interface ContinueWatching {
  courseId: number;
  courseTitle: string;
  courseThumbnail?: string;
  lessonId: number;
  lessonTitle: string;
  lastPositionSeconds: number;
  lessonDurationMinutes: number;
  courseProgress: number;
}

// Trading types
export enum TradeType {
  Buy = 0,
  Sell = 1
}

export interface Portfolio {
  id: number;
  userId: number;
  initialBalance: number;
  currentBalance: number;
  totalInvested: number;
  totalProfitLoss: number;
  totalProfitLossPercentage: number;
  portfolioValue: number;
  holdings: Holding[];
}

export interface Holding {
  id: number;
  symbol: string;
  companyName: string;
  quantity: number;
  averagePrice: number;
  currentPrice: number;
  investedAmount: number;
  currentValue: number;
  profitLoss: number;
  profitLossPercentage: number;
}

export interface Trade {
  id: number;
  symbol: string;
  companyName: string;
  tradeType: TradeType;
  quantity: number;
  price: number;
  totalAmount: number;
  tradeDate: string;
}

export interface StockQuote {
  symbol: string;
  companyName: string;
  currentPrice: number;
  change: number;
  changePercentage: number;
  high: number;
  low: number;
  open: number;
  previousClose: number;
  volume: number;
  lastUpdated: string;
}

export interface LeaderboardEntry {
  rank: number;
  userId: number;
  userName: string;
  profileImageUrl?: string;
  totalProfitLoss: number;
  totalProfitLossPercentage: number;
  portfolioValue: number;
  totalTrades: number;
}

// Quiz types
export interface Quiz {
  id: number;
  lessonId: number;
  title: string;
  questions: Question[];
  passingScore: number;
  durationMinutes: number;
}

export interface Question {
  questionNumber: number;
  question: string;
  options: string[];
  correctAnswer: number;
  explanation?: string;
}

export interface QuizResult {
  attemptId: number;
  quizId: number;
  quizTitle: string;
  score: number;
  isPassed: boolean;
  passingScore: number;
  totalQuestions: number;
  correctAnswers: number;
  timeTakenSeconds: number;
  attemptedAt: string;
}

// Forum types
export interface ForumTopic {
  id: number;
  userId: number;
  userName: string;
  userProfileImage?: string;
  title: string;
  content: string;
  category?: string;
  views: number;
  replyCount: number;
  isPinned: boolean;
  isLocked: boolean;
  createdAt: string;
  lastReplyAt?: string;
}

export interface ForumReply {
  id: number;
  topicId: number;
  userId: number;
  userName: string;
  userProfileImage?: string;
  content: string;
  upvotes: number;
  isAcceptedAnswer: boolean;
  createdAt: string;
  hasUpvoted: boolean;
}

// Live Class types
export enum LiveClassStatus {
  Scheduled = 0,
  Live = 1,
  Completed = 2,
  Cancelled = 3
}

export interface LiveClass {
  id: number;
  courseId?: number;
  courseTitle?: string;
  instructorId: number;
  instructorName: string;
  title: string;
  description?: string;
  scheduledDate: string;
  durationMinutes: number;
  meetingUrl?: string;
  recordingUrl?: string;
  status: LiveClassStatus;
}

// Certificate types
export interface Certificate {
  id: number;
  userId: number;
  userName: string;
  courseId: number;
  courseTitle: string;
  certificateNumber: string;
  issuedDate: string;
  certificateUrl?: string;
}

// API Response types
export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data?: T;
  errors?: string[];
}

export interface PagedResponse<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}
