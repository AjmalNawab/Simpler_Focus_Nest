# 🎯 QuizQuest Module

## Overview
QuizQuest is a comprehensive quiz management system built for the FocusNest application, designed specifically for high school students. It provides an interactive, engaging way to create, take, and review quizzes with multiple question types and instant feedback.

## ✨ Features

### Question Types Supported
1. **Multiple Choice Questions (MCQs)**
   - Multiple options with one correct answer
   - Instant scoring and feedback
   - Configurable points per question

2. **Fill-in-the-Blank Questions**
   - Text input with fuzzy matching
   - Tolerance for minor spelling mistakes
   - Configurable case sensitivity

3. **Matching Questions**
   - Connect items from two columns
   - Visual representation of left and right columns
   - Flexible answer format (e.g., "1-A, 2-B")

4. **Short Answer Questions**
   - Text input evaluation
   - Multiple correct answers supported
   - Fuzzy matching for variations

### Quiz Management
- **Create Custom Quizzes**: Build quizzes with any combination of question types
- **Subject Categorization**: Organize quizzes by subject (Math, Science, History, etc.)
- **Time Limits**: Optional time constraints for quizzes
- **Point System**: Configurable points per question
- **Question Ordering**: Arrange questions in any sequence

### User Experience
- **Interactive Interface**: Modern, colorful design suitable for high school students
- **Real-time Progress**: Track current question and score
- **Instant Feedback**: Immediate results after quiz completion
- **Retry Options**: Take quizzes multiple times to improve scores
- **Responsive Design**: Works on desktop and mobile devices

## 🏗️ Architecture

### Backend Components
- **Models**: `Quiz`, `Question`, `QuestionOption`, `QuestionAnswer`, `QuizAttempt`, `AttemptAnswer`
- **Controller**: `QuizController` with RESTful API endpoints
- **Database**: Entity Framework Core with SQLite
- **Fuzzy Matching**: Levenshtein distance algorithm for text similarity

### Frontend Components
- **QuizQuest.razor**: Main page component with multiple views
- **QuizService**: Service layer for API communication
- **Responsive CSS**: Modern styling with animations and hover effects

### API Endpoints
- `GET /api/quiz` - Retrieve all available quizzes
- `GET /api/quiz/{id}` - Get specific quiz details
- `POST /api/quiz` - Create new quiz
- `POST /api/quiz/submit` - Submit quiz answers and get results

## 🚀 Getting Started

### Prerequisites
- .NET 8.0
- Entity Framework Core
- SQLite database

### Installation
1. **Backend Setup**:
   ```bash
   cd backend
   dotnet ef migrations add AddQuizEntities
   dotnet ef database update
   ```

2. **Frontend Setup**:
   - The QuizService is automatically registered in `Program.cs`
   - CSS styles are included in `wwwroot/css/quizquest.css`

3. **Navigation**:
   - QuizQuest is accessible via the navigation menu
   - Direct URL: `/quizquest`

## 📱 User Interface

### Quiz List View
- Displays all available quizzes in card format
- Shows quiz title, subject, question count, and points
- Create new quiz button for teachers/administrators

### Create Quiz View
- Form-based quiz creation interface
- Dynamic question addition/removal
- Question type selection with appropriate input fields
- Option management for multiple choice questions
- Answer management for other question types

### Quiz Taking View
- Clean, distraction-free question display
- Progress indicators (current question, time remaining, score)
- Question-specific input controls
- Navigation between questions
- Submit button on final question

### Results View
- Visual score representation with color-coded circles
- Detailed breakdown of each question
- Correct/incorrect indicators
- Points earned per question
- Feedback and explanations
- Retry and return options

## 🎨 Design Features

### Visual Elements
- **Gradient Backgrounds**: Modern color schemes
- **Card-based Layout**: Clean, organized information display
- **Hover Effects**: Interactive elements with smooth transitions
- **Color-coded Scoring**: Visual feedback based on performance
- **Responsive Grid**: Adapts to different screen sizes

### Animations
- **Bounce-in Header**: Engaging entrance animation
- **Score Reveal**: Rotating score circle animation
- **Hover Transforms**: Subtle movement on interactive elements
- **Smooth Transitions**: Consistent timing across all interactions

## 🔧 Configuration

### Quiz Settings
- **Time Limits**: 0-120 minutes (0 = no limit)
- **Question Points**: 1-10 points per question
- **Fuzzy Matching**: 0-100% similarity threshold
- **Case Sensitivity**: Toggle for text-based questions

### Question Types
- **Multiple Choice**: 2-10 options per question
- **Text Input**: Single or multiple correct answers
- **Matching**: Flexible column pairing system

## 📊 Data Models

### Core Entities
```csharp
public class Quiz
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Subject { get; set; }
    public int TimeLimit { get; set; }
    public int UserId { get; set; }
    public List<Question> Questions { get; set; }
}

public class Question
{
    public int Id { get; set; }
    public string Text { get; set; }
    public QuestionType Type { get; set; }
    public int Points { get; set; }
    public List<QuestionOption> Options { get; set; }
    public List<QuestionAnswer> Answers { get; set; }
}
```

## 🔒 Security & Validation

### Input Validation
- Required field validation
- String length limits
- Numeric range validation
- Question count validation

### Data Integrity
- Foreign key relationships
- Cascade delete operations
- Unique constraints where appropriate

## 🧪 Testing

### Quiz Creation
1. Navigate to QuizQuest
2. Click "Create Quiz"
3. Fill in quiz details
4. Add questions with different types
5. Save and verify creation

### Quiz Taking
1. Select a quiz from the list
2. Answer questions of various types
3. Navigate between questions
4. Submit and review results
5. Retry if desired

## 🚧 Future Enhancements

### Planned Features
- **Image Support**: Add images to questions
- **Audio Questions**: Voice-based question types
- **Quiz Templates**: Pre-built quiz structures
- **Analytics**: Performance tracking and statistics
- **Collaboration**: Share quizzes between users
- **Export/Import**: Quiz data portability

### Technical Improvements
- **Real-time Updates**: WebSocket integration
- **Offline Support**: Progressive Web App features
- **Advanced Scoring**: Partial credit and bonus points
- **Question Banks**: Reusable question libraries

## 🤝 Contributing

### Development Guidelines
- Follow existing code patterns
- Maintain responsive design principles
- Ensure accessibility compliance
- Write comprehensive tests
- Update documentation

### Code Structure
- Separate concerns (UI, business logic, data access)
- Use dependency injection
- Implement proper error handling
- Follow C# naming conventions

## 📝 License

This module is part of the FocusNest application and follows the same licensing terms.

## 🆘 Support

For issues or questions related to QuizQuest:
1. Check the existing documentation
2. Review the code comments
3. Test with different question types
4. Verify database migrations
5. Check browser console for errors

---

**QuizQuest** - Making learning interactive and engaging! 🎯✨
