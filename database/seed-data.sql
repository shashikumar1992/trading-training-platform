-- Trading Platform Seed Data
-- Sample data for development and testing

USE trading_platform;

-- Insert Admin User (password: Admin@123)
INSERT INTO Users (Email, PasswordHash, FullName, Phone, Role, IsActive, EmailVerified) VALUES
('admin@tradinglearn.com', '$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/X4x8x8x8x8x8x8x8x', 'System Admin', '+919876543210', 2, TRUE, TRUE);

-- Insert Instructor Users (password: Instructor@123)
INSERT INTO Users (Email, PasswordHash, FullName, Phone, Role, IsActive, EmailVerified) VALUES
('rajesh.sharma@tradinglearn.com', '$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/X4x8x8x8x8x8x8x8x', 'Rajesh Sharma', '+919876543211', 1, TRUE, TRUE),
('priya.patel@tradinglearn.com', '$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/X4x8x8x8x8x8x8x8x', 'Priya Patel', '+919876543212', 1, TRUE, TRUE),
('amit.kumar@tradinglearn.com', '$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/X4x8x8x8x8x8x8x8x', 'Amit Kumar', '+919876543213', 1, TRUE, TRUE);

-- Insert Student Users (password: Student@123)
INSERT INTO Users (Email, PasswordHash, FullName, Phone, Role, IsActive, EmailVerified) VALUES
('student1@example.com', '$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/X4x8x8x8x8x8x8x8x', 'Rahul Verma', '+919876543214', 0, TRUE, TRUE),
('student2@example.com', '$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/X4x8x8x8x8x8x8x8x', 'Sneha Gupta', '+919876543215', 0, TRUE, TRUE),
('student3@example.com', '$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/X4x8x8x8x8x8x8x8x', 'Vikram Singh', '+919876543216', 0, TRUE, TRUE);

-- Insert Courses
INSERT INTO Courses (Title, Description, ThumbnailUrl, InstructorId, Category, Level, Price, DurationHours, IsPublished, WhatYouWillLearn, Requirements) VALUES
('Stock Market Basics for Beginners',
 'Learn the fundamentals of stock market investing in India. This comprehensive course covers everything from understanding how the stock market works to placing your first trade.',
 '/images/courses/stock-basics.jpg', 2, 'Basics', 0, 999.00, 8, TRUE,
 'Understand how stock markets work\nLearn about NSE and BSE\nOpen and manage a demat account\nUnderstand different types of orders\nRead and analyze stock charts',
 'No prior trading experience required\nBasic understanding of finance helpful'),

('Technical Analysis Masterclass',
 'Master the art of technical analysis with this in-depth course. Learn to read charts, identify patterns, and make informed trading decisions using technical indicators.',
 '/images/courses/technical-analysis.jpg', 2, 'Technical Analysis', 1, 2999.00, 15, TRUE,
 'Read and interpret candlestick charts\nIdentify support and resistance levels\nUse moving averages and RSI\nRecognize chart patterns\nDevelop a trading strategy',
 'Basic understanding of stock markets\nCompleted beginner course or equivalent'),

('Options Trading Strategies',
 'Unlock the power of options trading with advanced strategies. Learn how to use options for hedging, income generation, and speculation in the Indian derivatives market.',
 '/images/courses/options-trading.jpg', 3, 'Derivatives', 2, 4999.00, 20, TRUE,
 'Understand options basics: calls and puts\nLearn about Greeks and their impact\nMaster popular strategies like covered calls\nManage risk in options trading\nTrade on NSE F&O segment',
 'Solid understanding of stock market basics\nFamiliarity with technical analysis\nMinimum 6 months trading experience'),

('Fundamental Analysis Deep Dive',
 'Learn to analyze companies like a professional investor. This course teaches you how to evaluate financial statements, assess company value, and identify winning stocks.',
 '/images/courses/fundamental-analysis.jpg', 4, 'Fundamental Analysis', 1, 3499.00, 12, TRUE,
 'Read and analyze financial statements\nUnderstand key financial ratios\nEvaluate company management\nAssess competitive advantages\nBuild a value investing portfolio',
 'Basic accounting knowledge helpful\nUnderstanding of stock market basics'),

('Intraday Trading Masterclass',
 'Become a successful intraday trader with proven strategies and risk management techniques. Learn to capitalize on short-term market movements.',
 '/images/courses/intraday-trading.jpg', 2, 'Trading Strategies', 2, 5999.00, 18, TRUE,
 'Identify intraday trading opportunities\nMaster scalping and momentum strategies\nUse level 2 data effectively\nManage risk and position sizing\nControl trading psychology',
 'Strong technical analysis skills\nMinimum 1 year trading experience\nHigh-speed internet connection');

-- Insert Modules for Course 1 (Stock Market Basics)
INSERT INTO Modules (CourseId, Title, Description, SequenceOrder) VALUES
(1, 'Introduction to Stock Markets', 'Understanding what stock markets are and why they exist', 1),
(1, 'Indian Stock Exchanges', 'Learn about NSE, BSE, and how they operate', 2),
(1, 'Getting Started with Trading', 'Opening accounts and placing your first order', 3),
(1, 'Understanding Stock Prices', 'What moves stock prices and how to read them', 4);

-- Insert Modules for Course 2 (Technical Analysis)
INSERT INTO Modules (CourseId, Title, Description, SequenceOrder) VALUES
(2, 'Chart Types and Timeframes', 'Understanding different chart types and choosing the right timeframe', 1),
(2, 'Candlestick Patterns', 'Mastering candlestick patterns for better entries', 2),
(2, 'Technical Indicators', 'Using popular indicators like RSI, MACD, and Moving Averages', 3),
(2, 'Chart Patterns', 'Identifying and trading chart patterns', 4),
(2, 'Building a Trading System', 'Creating your own trading strategy', 5);

-- Insert Lessons for Module 1 of Course 1
INSERT INTO Lessons (ModuleId, Title, VideoUrl, Content, DurationMinutes, SequenceOrder, IsPreview) VALUES
(1, 'What is a Stock Market?', '/videos/course1/lesson1.mp4', 'In this lesson, we explore what stock markets are and their role in the economy.', 15, 1, TRUE),
(1, 'History of Indian Stock Markets', '/videos/course1/lesson2.mp4', 'Learn about the evolution of stock trading in India from its origins to today.', 20, 2, FALSE),
(1, 'Key Market Participants', '/videos/course1/lesson3.mp4', 'Understanding who participates in the market: retail investors, FIIs, DIIs, etc.', 18, 3, FALSE),
(1, 'Market Regulators: SEBI', '/videos/course1/lesson4.mp4', 'The role of SEBI in protecting investors and regulating markets.', 15, 4, FALSE);

-- Insert Lessons for Module 2 of Course 1
INSERT INTO Lessons (ModuleId, Title, VideoUrl, Content, DurationMinutes, SequenceOrder, IsPreview) VALUES
(2, 'National Stock Exchange (NSE)', '/videos/course1/lesson5.mp4', 'Deep dive into India''s largest stock exchange.', 25, 1, FALSE),
(2, 'Bombay Stock Exchange (BSE)', '/videos/course1/lesson6.mp4', 'Understanding Asia''s oldest stock exchange.', 20, 2, FALSE),
(2, 'Indices: Nifty 50 and Sensex', '/videos/course1/lesson7.mp4', 'What are indices and why they matter.', 22, 3, FALSE),
(2, 'Trading Hours and Sessions', '/videos/course1/lesson8.mp4', 'Understanding market timing in India.', 12, 4, FALSE);

-- Insert Lessons for Module 1 of Course 2 (Technical Analysis)
INSERT INTO Lessons (ModuleId, Title, VideoUrl, Content, DurationMinutes, SequenceOrder, IsPreview) VALUES
(5, 'Introduction to Charts', '/videos/course2/lesson1.mp4', 'Understanding the basics of price charts.', 20, 1, TRUE),
(5, 'Line Charts vs Bar Charts', '/videos/course2/lesson2.mp4', 'Comparing different chart types.', 15, 2, FALSE),
(5, 'Candlestick Charts Basics', '/videos/course2/lesson3.mp4', 'Introduction to Japanese candlesticks.', 25, 3, FALSE),
(5, 'Choosing the Right Timeframe', '/videos/course2/lesson4.mp4', 'How to select timeframes for your trading style.', 18, 4, FALSE);

-- Insert Sample Enrollments
INSERT INTO Enrollments (UserId, CourseId, EnrolledDate, ProgressPercentage, IsCompleted) VALUES
(5, 1, DATE_SUB(NOW(), INTERVAL 30 DAY), 75.00, FALSE),
(5, 2, DATE_SUB(NOW(), INTERVAL 15 DAY), 30.00, FALSE),
(6, 1, DATE_SUB(NOW(), INTERVAL 45 DAY), 100.00, TRUE),
(6, 3, DATE_SUB(NOW(), INTERVAL 10 DAY), 15.00, FALSE),
(7, 1, DATE_SUB(NOW(), INTERVAL 20 DAY), 50.00, FALSE),
(7, 2, DATE_SUB(NOW(), INTERVAL 5 DAY), 10.00, FALSE);

-- Insert Sample Payments
INSERT INTO Payments (UserId, CourseId, Amount, PaymentMethod, TransactionId, Status, PaymentDate) VALUES
(5, 1, 999.00, 'razorpay', 'pay_test_001', 1, DATE_SUB(NOW(), INTERVAL 30 DAY)),
(5, 2, 2999.00, 'razorpay', 'pay_test_002', 1, DATE_SUB(NOW(), INTERVAL 15 DAY)),
(6, 1, 999.00, 'razorpay', 'pay_test_003', 1, DATE_SUB(NOW(), INTERVAL 45 DAY)),
(6, 3, 4999.00, 'razorpay', 'pay_test_004', 1, DATE_SUB(NOW(), INTERVAL 10 DAY)),
(7, 1, 799.00, 'razorpay', 'pay_test_005', 1, DATE_SUB(NOW(), INTERVAL 20 DAY));

-- Insert Virtual Trading Portfolios
INSERT INTO VirtualTradingPortfolios (UserId, InitialBalance, CurrentBalance, TotalInvested, TotalProfitLoss) VALUES
(5, 100000.00, 112500.00, 75000.00, 12500.00),
(6, 100000.00, 95000.00, 60000.00, -5000.00),
(7, 100000.00, 100000.00, 0.00, 0.00);

-- Insert Sample Holdings for User 5
INSERT INTO PortfolioHoldings (PortfolioId, Symbol, CompanyName, Quantity, AveragePrice, CurrentPrice, InvestedAmount, CurrentValue, ProfitLoss, ProfitLossPercentage) VALUES
(1, 'RELIANCE', 'Reliance Industries Ltd', 10, 2500.00, 2750.00, 25000.00, 27500.00, 2500.00, 10.00),
(1, 'TCS', 'Tata Consultancy Services', 5, 3500.00, 3650.00, 17500.00, 18250.00, 750.00, 4.29),
(1, 'INFY', 'Infosys Ltd', 15, 1500.00, 1580.00, 22500.00, 23700.00, 1200.00, 5.33),
(1, 'HDFC', 'HDFC Bank Ltd', 8, 1625.00, 1550.00, 13000.00, 12400.00, -600.00, -4.62);

-- Insert Sample Trades
INSERT INTO VirtualTrades (PortfolioId, Symbol, CompanyName, TradeType, Quantity, Price, TotalAmount, TradeDate) VALUES
(1, 'RELIANCE', 'Reliance Industries Ltd', 0, 10, 2500.00, 25000.00, DATE_SUB(NOW(), INTERVAL 20 DAY)),
(1, 'TCS', 'Tata Consultancy Services', 0, 5, 3500.00, 17500.00, DATE_SUB(NOW(), INTERVAL 15 DAY)),
(1, 'INFY', 'Infosys Ltd', 0, 15, 1500.00, 22500.00, DATE_SUB(NOW(), INTERVAL 10 DAY)),
(1, 'HDFC', 'HDFC Bank Ltd', 0, 8, 1625.00, 13000.00, DATE_SUB(NOW(), INTERVAL 5 DAY));

-- Insert Live Classes
INSERT INTO LiveClasses (CourseId, InstructorId, Title, Description, ScheduledDate, DurationMinutes, Status) VALUES
(1, 2, 'Market Analysis: Current Trends', 'Live session discussing current market trends and opportunities', DATE_ADD(NOW(), INTERVAL 2 DAY), 60, 0),
(2, 2, 'Technical Analysis Q&A Session', 'Get your technical analysis questions answered live', DATE_ADD(NOW(), INTERVAL 5 DAY), 90, 0),
(3, 3, 'Options Strategies Workshop', 'Hands-on workshop on implementing options strategies', DATE_ADD(NOW(), INTERVAL 7 DAY), 120, 0),
(NULL, 4, 'Weekly Market Outlook', 'Free weekly session on market outlook', DATE_ADD(NOW(), INTERVAL 1 DAY), 45, 0);

-- Insert Forum Topics
INSERT INTO ForumTopics (UserId, Title, Content, Category, Views) VALUES
(5, 'Best books for learning technical analysis?', 'I''m looking for book recommendations to improve my technical analysis skills. What books have helped you the most?', 'Learning Resources', 125),
(6, 'How to manage emotions while trading?', 'I find it difficult to control my emotions during volatile market conditions. Any tips from experienced traders?', 'Trading Psychology', 89),
(7, 'Understanding options Greeks', 'Can someone explain Delta, Gamma, Theta, and Vega in simple terms? I''m having trouble understanding their practical applications.', 'Options Trading', 156),
(5, 'Intraday vs Swing Trading - Which is better?', 'For someone with a full-time job, should I focus on intraday or swing trading? Looking for pros and cons of each approach.', 'Trading Strategies', 203);

-- Insert Forum Replies
INSERT INTO ForumReplies (TopicId, UserId, Content, Upvotes, IsAcceptedAnswer) VALUES
(1, 6, 'I highly recommend "Technical Analysis of the Financial Markets" by John Murphy. It''s considered the bible of technical analysis.', 15, TRUE),
(1, 7, '"Japanese Candlestick Charting Techniques" by Steve Nison is another excellent book for understanding price action.', 8, FALSE),
(2, 5, 'Having a trading plan and sticking to it has helped me a lot. Also, never risk more than 1-2% of your capital on a single trade.', 12, FALSE),
(2, 7, 'Meditation and maintaining a trading journal have been game-changers for me. You can identify patterns in your emotional decisions.', 9, TRUE),
(3, 6, 'Think of Delta as speed, Gamma as acceleration, Theta as time decay, and Vega as sensitivity to volatility. That simplified it for me.', 18, TRUE),
(4, 6, 'For someone with a full-time job, swing trading is definitely more suitable. You can analyze markets after work hours and don''t need to watch screens all day.', 22, TRUE),
(4, 7, 'Agreed with the above. Intraday requires constant attention and quick decisions. Swing trading gives you more time to think.', 14, FALSE);

-- Insert Coupons
INSERT INTO Coupons (Code, Description, DiscountPercentage, MaxDiscountAmount, MinPurchaseAmount, ValidFrom, ValidTo, MaxUsageCount, IsActive) VALUES
('WELCOME20', 'Welcome discount for new users', 20.00, 500.00, 999.00, NOW(), DATE_ADD(NOW(), INTERVAL 90 DAY), 1000, TRUE),
('DIWALI30', 'Diwali special offer', 30.00, 1500.00, 2999.00, NOW(), DATE_ADD(NOW(), INTERVAL 30 DAY), 500, TRUE),
('PREMIUM50', 'Premium course discount', 50.00, 2500.00, 4999.00, NOW(), DATE_ADD(NOW(), INTERVAL 60 DAY), 100, TRUE);

-- Insert sample certificate for completed course
INSERT INTO Certificates (UserId, CourseId, CertificateNumber, IssuedDate) VALUES
(6, 1, 'TL-2024-001-SM-BASICS', DATE_SUB(NOW(), INTERVAL 5 DAY));
