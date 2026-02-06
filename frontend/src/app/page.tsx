import Link from 'next/link';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';

export default function HomePage() {
  const features = [
    {
      title: 'Expert-Led Courses',
      description: 'Learn from industry professionals with years of trading experience in Indian markets.',
      icon: '📚',
    },
    {
      title: 'Virtual Trading',
      description: 'Practice trading with ₹1,00,000 virtual capital. Zero risk, real market data.',
      icon: '📈',
    },
    {
      title: 'Live Classes',
      description: 'Join live sessions with instructors for real-time market analysis and Q&A.',
      icon: '🎥',
    },
    {
      title: 'Community Forum',
      description: 'Connect with fellow traders, share insights, and learn from the community.',
      icon: '💬',
    },
  ];

  const popularCourses = [
    {
      title: 'Stock Market Basics',
      level: 'Beginner',
      price: '₹999',
      students: '2,500+',
    },
    {
      title: 'Technical Analysis Masterclass',
      level: 'Intermediate',
      price: '₹2,999',
      students: '1,800+',
    },
    {
      title: 'Options Trading Strategies',
      level: 'Advanced',
      price: '₹4,999',
      students: '1,200+',
    },
  ];

  return (
    <div className="flex flex-col">
      {/* Hero Section */}
      <section className="bg-gradient-to-br from-primary/10 via-background to-background py-20">
        <div className="container">
          <div className="max-w-3xl mx-auto text-center space-y-6">
            <Badge variant="secondary" className="mb-4">
              India&apos;s Premier Trading Education Platform
            </Badge>
            <h1 className="text-4xl md:text-6xl font-bold tracking-tight">
              Master the Art of <span className="text-primary">Stock Trading</span>
            </h1>
            <p className="text-xl text-muted-foreground">
              Learn to trade and invest in the Indian stock market with expert-led courses,
              virtual trading practice, and a supportive community.
            </p>
            <div className="flex flex-col sm:flex-row gap-4 justify-center pt-4">
              <Button size="lg" asChild>
                <Link href="/courses">Explore Courses</Link>
              </Button>
              <Button size="lg" variant="outline" asChild>
                <Link href="/trading">Try Virtual Trading</Link>
              </Button>
            </div>
          </div>
        </div>
      </section>

      {/* Features Section */}
      <section className="py-20 bg-muted/50">
        <div className="container">
          <div className="text-center mb-12">
            <h2 className="text-3xl font-bold">Why Choose TradingLearn?</h2>
            <p className="text-muted-foreground mt-2">
              Everything you need to become a successful trader
            </p>
          </div>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
            {features.map((feature) => (
              <Card key={feature.title} className="text-center">
                <CardHeader>
                  <div className="text-4xl mb-2">{feature.icon}</div>
                  <CardTitle className="text-lg">{feature.title}</CardTitle>
                </CardHeader>
                <CardContent>
                  <CardDescription>{feature.description}</CardDescription>
                </CardContent>
              </Card>
            ))}
          </div>
        </div>
      </section>

      {/* Popular Courses Section */}
      <section className="py-20">
        <div className="container">
          <div className="flex justify-between items-center mb-12">
            <div>
              <h2 className="text-3xl font-bold">Popular Courses</h2>
              <p className="text-muted-foreground mt-2">Start your trading journey today</p>
            </div>
            <Button variant="outline" asChild>
              <Link href="/courses">View All Courses</Link>
            </Button>
          </div>
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
            {popularCourses.map((course) => (
              <Card key={course.title} className="hover:shadow-lg transition-shadow">
                <CardHeader>
                  <div className="flex justify-between items-start">
                    <Badge variant={
                      course.level === 'Beginner' ? 'default' :
                      course.level === 'Intermediate' ? 'secondary' : 'outline'
                    }>
                      {course.level}
                    </Badge>
                    <span className="text-xl font-bold text-primary">{course.price}</span>
                  </div>
                  <CardTitle className="mt-4">{course.title}</CardTitle>
                </CardHeader>
                <CardContent>
                  <p className="text-sm text-muted-foreground">{course.students} students enrolled</p>
                  <Button className="w-full mt-4" asChild>
                    <Link href="/courses">Learn More</Link>
                  </Button>
                </CardContent>
              </Card>
            ))}
          </div>
        </div>
      </section>

      {/* CTA Section */}
      <section className="py-20 bg-primary text-primary-foreground">
        <div className="container text-center">
          <h2 className="text-3xl font-bold mb-4">Ready to Start Your Trading Journey?</h2>
          <p className="text-lg opacity-90 mb-8 max-w-2xl mx-auto">
            Join thousands of successful traders who started with TradingLearn.
            Get access to expert courses, virtual trading, and community support.
          </p>
          <Button size="lg" variant="secondary" asChild>
            <Link href="/register">Get Started for Free</Link>
          </Button>
        </div>
      </section>
    </div>
  );
}
