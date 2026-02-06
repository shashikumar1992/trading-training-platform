-- Trading Platform Database Schema
-- MySQL 8.0+

CREATE DATABASE IF NOT EXISTS trading_platform;
USE trading_platform;

-- Users Table
CREATE TABLE IF NOT EXISTS Users (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Email VARCHAR(255) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    FullName VARCHAR(255) NOT NULL,
    Phone VARCHAR(15),
    Role TINYINT DEFAULT 0, -- 0: Student, 1: Instructor, 2: Admin
    SubscriptionTier TINYINT DEFAULT 0, -- 0: Free, 1: Basic, 2: Premium
    SubscriptionExpiry DATETIME,
    IsActive BOOLEAN DEFAULT TRUE,
    EmailVerified BOOLEAN DEFAULT FALSE,
    EmailVerificationToken VARCHAR(255),
    PasswordResetToken VARCHAR(255),
    PasswordResetTokenExpiry DATETIME,
    ProfileImageUrl VARCHAR(500),
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_users_email (Email),
    INDEX idx_users_role (Role)
);

-- Refresh Tokens Table
CREATE TABLE IF NOT EXISTS RefreshTokens (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL,
    Token VARCHAR(500) NOT NULL UNIQUE,
    ExpiresAt DATETIME NOT NULL,
    IsRevoked BOOLEAN DEFAULT FALSE,
    RevokedAt DATETIME,
    ReplacedByToken VARCHAR(500),
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    INDEX idx_refreshtokens_token (Token)
);

-- Courses Table
CREATE TABLE IF NOT EXISTS Courses (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Title VARCHAR(255) NOT NULL,
    Description TEXT,
    ThumbnailUrl VARCHAR(500),
    InstructorId INT NOT NULL,
    Category VARCHAR(100),
    Level TINYINT DEFAULT 0, -- 0: Beginner, 1: Intermediate, 2: Advanced
    Price DECIMAL(10,2) NOT NULL DEFAULT 0,
    DurationHours INT DEFAULT 0,
    IsPublished BOOLEAN DEFAULT FALSE,
    WhatYouWillLearn TEXT,
    Requirements TEXT,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (InstructorId) REFERENCES Users(Id) ON DELETE RESTRICT,
    INDEX idx_courses_category (Category),
    INDEX idx_courses_level (Level),
    INDEX idx_courses_published (IsPublished)
);

-- Modules Table
CREATE TABLE IF NOT EXISTS Modules (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    CourseId INT NOT NULL,
    Title VARCHAR(255) NOT NULL,
    Description TEXT,
    SequenceOrder INT DEFAULT 0,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (CourseId) REFERENCES Courses(Id) ON DELETE CASCADE,
    INDEX idx_modules_course (CourseId)
);

-- Lessons Table
CREATE TABLE IF NOT EXISTS Lessons (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    ModuleId INT NOT NULL,
    Title VARCHAR(255) NOT NULL,
    VideoUrl VARCHAR(500),
    Content TEXT,
    DurationMinutes INT DEFAULT 0,
    SequenceOrder INT DEFAULT 0,
    IsPreview BOOLEAN DEFAULT FALSE,
    ResourcesUrl VARCHAR(500),
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (ModuleId) REFERENCES Modules(Id) ON DELETE CASCADE,
    INDEX idx_lessons_module (ModuleId)
);

-- Enrollments Table
CREATE TABLE IF NOT EXISTS Enrollments (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL,
    CourseId INT NOT NULL,
    EnrolledDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    ProgressPercentage DECIMAL(5,2) DEFAULT 0,
    IsCompleted BOOLEAN DEFAULT FALSE,
    CompletedDate DATETIME,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (CourseId) REFERENCES Courses(Id) ON DELETE CASCADE,
    UNIQUE KEY uk_enrollment (UserId, CourseId),
    INDEX idx_enrollments_user (UserId),
    INDEX idx_enrollments_course (CourseId)
);

-- User Progress Table
CREATE TABLE IF NOT EXISTS UserProgress (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL,
    LessonId INT NOT NULL,
    IsCompleted BOOLEAN DEFAULT FALSE,
    LastPositionSeconds INT DEFAULT 0,
    LastAccessed DATETIME DEFAULT CURRENT_TIMESTAMP,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (LessonId) REFERENCES Lessons(Id) ON DELETE CASCADE,
    UNIQUE KEY uk_user_progress (UserId, LessonId),
    INDEX idx_progress_user (UserId)
);

-- Payments Table
CREATE TABLE IF NOT EXISTS Payments (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL,
    CourseId INT,
    Amount DECIMAL(10,2) NOT NULL,
    PaymentMethod VARCHAR(50),
    TransactionId VARCHAR(255) UNIQUE,
    RazorpayOrderId VARCHAR(255),
    RazorpayPaymentId VARCHAR(255),
    RazorpaySignature VARCHAR(500),
    Status TINYINT DEFAULT 0, -- 0: Pending, 1: Success, 2: Failed, 3: Refunded
    PaymentDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    Description VARCHAR(500),
    CouponCode VARCHAR(50),
    DiscountAmount DECIMAL(10,2),
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (CourseId) REFERENCES Courses(Id) ON DELETE SET NULL,
    INDEX idx_payments_user (UserId),
    INDEX idx_payments_status (Status)
);

-- Quizzes Table
CREATE TABLE IF NOT EXISTS Quizzes (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    LessonId INT NOT NULL UNIQUE,
    Title VARCHAR(255),
    Questions JSON,
    PassingScore INT DEFAULT 70,
    DurationMinutes INT DEFAULT 15,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (LessonId) REFERENCES Lessons(Id) ON DELETE CASCADE
);

-- Quiz Attempts Table
CREATE TABLE IF NOT EXISTS QuizAttempts (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL,
    QuizId INT NOT NULL,
    Score DECIMAL(5,2) NOT NULL,
    Answers JSON,
    IsPassed BOOLEAN NOT NULL,
    TimeTakenSeconds INT DEFAULT 0,
    AttemptedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (QuizId) REFERENCES Quizzes(Id) ON DELETE CASCADE,
    INDEX idx_quizattempts_user (UserId),
    INDEX idx_quizattempts_quiz (QuizId)
);

-- Certificates Table
CREATE TABLE IF NOT EXISTS Certificates (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL,
    CourseId INT NOT NULL,
    CertificateNumber VARCHAR(100) NOT NULL UNIQUE,
    IssuedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    CertificateUrl VARCHAR(500),
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (CourseId) REFERENCES Courses(Id) ON DELETE CASCADE,
    INDEX idx_certificates_number (CertificateNumber)
);

-- Virtual Trading Portfolios Table
CREATE TABLE IF NOT EXISTS VirtualTradingPortfolios (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL UNIQUE,
    InitialBalance DECIMAL(15,2) DEFAULT 100000,
    CurrentBalance DECIMAL(15,2) DEFAULT 100000,
    TotalInvested DECIMAL(15,2) DEFAULT 0,
    TotalProfitLoss DECIMAL(15,2) DEFAULT 0,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);

-- Portfolio Holdings Table
CREATE TABLE IF NOT EXISTS PortfolioHoldings (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    PortfolioId INT NOT NULL,
    Symbol VARCHAR(50) NOT NULL,
    CompanyName VARCHAR(255),
    Quantity INT NOT NULL,
    AveragePrice DECIMAL(10,2) NOT NULL,
    CurrentPrice DECIMAL(10,2) NOT NULL,
    InvestedAmount DECIMAL(15,2) NOT NULL,
    CurrentValue DECIMAL(15,2) NOT NULL,
    ProfitLoss DECIMAL(15,2) DEFAULT 0,
    ProfitLossPercentage DECIMAL(10,2) DEFAULT 0,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (PortfolioId) REFERENCES VirtualTradingPortfolios(Id) ON DELETE CASCADE,
    UNIQUE KEY uk_holding (PortfolioId, Symbol),
    INDEX idx_holdings_symbol (Symbol)
);

-- Virtual Trades Table
CREATE TABLE IF NOT EXISTS VirtualTrades (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    PortfolioId INT NOT NULL,
    Symbol VARCHAR(50) NOT NULL,
    CompanyName VARCHAR(255),
    TradeType TINYINT NOT NULL, -- 0: Buy, 1: Sell
    Quantity INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    TotalAmount DECIMAL(15,2) NOT NULL,
    TradeDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (PortfolioId) REFERENCES VirtualTradingPortfolios(Id) ON DELETE CASCADE,
    INDEX idx_trades_portfolio (PortfolioId),
    INDEX idx_trades_symbol (Symbol),
    INDEX idx_trades_date (TradeDate)
);

-- Live Classes Table
CREATE TABLE IF NOT EXISTS LiveClasses (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    CourseId INT,
    InstructorId INT NOT NULL,
    Title VARCHAR(255) NOT NULL,
    Description TEXT,
    ScheduledDate DATETIME NOT NULL,
    DurationMinutes INT DEFAULT 60,
    MeetingUrl VARCHAR(500),
    RecordingUrl VARCHAR(500),
    Status TINYINT DEFAULT 0, -- 0: Scheduled, 1: Live, 2: Completed, 3: Cancelled
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (CourseId) REFERENCES Courses(Id) ON DELETE SET NULL,
    FOREIGN KEY (InstructorId) REFERENCES Users(Id) ON DELETE RESTRICT,
    INDEX idx_liveclasses_date (ScheduledDate),
    INDEX idx_liveclasses_status (Status)
);

-- Forum Topics Table
CREATE TABLE IF NOT EXISTS ForumTopics (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL,
    Title VARCHAR(255) NOT NULL,
    Content TEXT NOT NULL,
    Category VARCHAR(100),
    Views INT DEFAULT 0,
    IsPinned BOOLEAN DEFAULT FALSE,
    IsLocked BOOLEAN DEFAULT FALSE,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    INDEX idx_forumtopics_category (Category),
    INDEX idx_forumtopics_created (CreatedAt)
);

-- Forum Replies Table
CREATE TABLE IF NOT EXISTS ForumReplies (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    TopicId INT NOT NULL,
    UserId INT NOT NULL,
    Content TEXT NOT NULL,
    Upvotes INT DEFAULT 0,
    IsAcceptedAnswer BOOLEAN DEFAULT FALSE,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (TopicId) REFERENCES ForumTopics(Id) ON DELETE CASCADE,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE RESTRICT,
    INDEX idx_forumreplies_topic (TopicId)
);

-- Coupons Table
CREATE TABLE IF NOT EXISTS Coupons (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Code VARCHAR(50) NOT NULL UNIQUE,
    Description VARCHAR(255),
    DiscountPercentage DECIMAL(5,2) NOT NULL,
    MaxDiscountAmount DECIMAL(10,2),
    MinPurchaseAmount DECIMAL(10,2),
    ValidFrom DATETIME NOT NULL,
    ValidTo DATETIME NOT NULL,
    MaxUsageCount INT,
    CurrentUsageCount INT DEFAULT 0,
    IsActive BOOLEAN DEFAULT TRUE,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_coupons_code (Code),
    INDEX idx_coupons_active (IsActive)
);
