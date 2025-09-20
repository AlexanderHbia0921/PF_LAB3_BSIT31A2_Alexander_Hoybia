# Greed Island Card Collection

A vibrant web application for managing and displaying collectible cards inspired by the Greed Island arc from Hunter x Hunter. This ASP.NET Core MVC application features an authentic game card aesthetic with modern, readable design elements.

## 🎮 Features

### Card Management
- **Create Cards**: Add new cards with complete information including card number, type, rarity, and effects
- **View Collection**: Browse all cards in a responsive grid layout with authentic trading card design
- **Edit Cards**: Update existing card information with user-friendly forms
- **Delete Cards**: Remove cards with confirmation dialogs
- **Detailed View**: Examine individual cards with enlarged display and complete information

### Authentic Game Card Design
- **Vibrant Aesthetics**: Rich golden gradients with ruby red headers
- **Magical Effects**: Shimmer animations, glowing borders, and hover effects
- **Rarity System**: Color-coded borders and special effects based on card rarity
- **3D Styling**: Raised card effects with realistic shadows and depth
- **Responsive Design**: Works perfectly on desktop, tablet, and mobile devices

### Card Properties
- **Card Number**: Unique identifier (01-99)
- **Name**: Card title with elegant typography
- **Type**: Classification (SS-1, SS-2, SS-3, A, B, C)
- **Rarity**: Common, Uncommon, Rare, Epic, Legendary (with special effects)
- **Image**: Character or effect artwork
- **Effect**: Magical abilities and powers description
- **Usage Limit**: Restrictions on card usage
- **Description**: Additional card information

## 🛠️ Technology Stack

- **Framework**: ASP.NET Core 8.0 MVC
- **Database**: SQLite with Entity Framework Core
- **Frontend**: HTML5, CSS3, Bootstrap 5
- **Fonts**: Google Fonts (Inter, Poppins)
- **Icons**: Emoji-based action buttons
- **Animations**: CSS transitions and keyframes

## 📋 Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022 or Visual Studio Code
- Git (for version control)

## 🚀 Installation

### 1. Clone the Repository
```bash
git clone <repository-url>
cd PF_LAB3_BSIT31A2_Alexander_Hoybia
```

### 2. Restore Dependencies
```bash
dotnet restore
```

### 3. Database Setup
```bash
# Create and apply migrations
dotnet ef migrations add InitialCreate --context GreedDbContext
dotnet ef database update --context GreedDbContext
```

### 4. Run the Application
```bash
dotnet run
```

The application will start at `https://localhost:5001` or `http://localhost:5000`

## 🎯 Usage Guide

### Creating a New Card
1. Navigate to the Cards section
2. Click "Create New Card"
3. Fill in the form with card details:
   - **Card Number**: Enter a unique number (1-999)
   - **Type**: Select from dropdown (SS-1, SS-2, SS-3, A, B, C)
   - **Name**: Enter the card name
   - **Rarity**: Select from dropdown
   - **Image URL**: Paste a valid image URL
   - **Effect**: Describe the card's magical abilities
   - **Usage Limit**: Specify usage restrictions
4. Click "Create Card"

### Viewing Cards
- **Grid View**: Main cards page displays all cards in a responsive grid
- **Card Details**: Click the view button (👁️) to see enlarged card view
- **Hover Effects**: Hover over cards to see magical animations

### Editing Cards
1. Click the edit button (✏️) on any card
2. Modify the desired fields
3. Click "Save Changes"

### Deleting Cards
1. Click the delete button (🗑️) on any card
2. Review the confirmation page
3. Click "Delete Forever" to confirm

### Mobile Experience
- Touch-friendly interface with large buttons
- Always-visible action buttons in card corners
- Responsive design adapts to all screen sizes

## 🎨 Design Features

### Card Aesthetic
- **Golden Background**: Rich cream-to-gold gradients
- **Ruby Header**: Deep red gradient with glowing text
- **Magical Borders**: Thick bronze borders with 3D effects
- **Shimmer Animation**: Light sweep effect on hover
- **Rarity Glows**: Special effects based on card rarity

### Typography
- **Primary Font**: Inter (clean, readable sans-serif)
- **Accent Font**: Poppins (modern headings)
- **Proper Contrast**: WCAG-compliant color combinations
- **Text Effects**: Shadows and glows for premium feel

### Interactive Elements
- **Hover Animations**: Cards lift and glow
- **Button States**: Clear visual feedback
- **Loading States**: Smooth transitions
- **Touch Targets**: Properly sized for mobile

## 🗂️ Project Structure

```
PF_LAB3_BSIT31A2_Alexander_Hoybia/
├── Controllers/
│   ├── CardsController.cs      # Card CRUD operations
│   └── HomeController.cs       # Home page controller
├── Data/
│   └── GreedDbContext.cs       # Database context
├── Models/
│   ├── Card.cs                 # Card entity model
│   └── ErrorViewModel.cs       # Error handling
├── Views/
│   ├── Cards/
│   │   ├── Index.cshtml        # Card grid view
│   │   ├── Create.cshtml       # Create card form
│   │   ├── Edit.cshtml         # Edit card form
│   │   ├── Details.cshtml      # Card detail view
│   │   └── Delete.cshtml       # Delete confirmation
│   ├── Shared/
│   │   └── _Layout.cshtml      # Main layout
│   └── Home/
│       └── Index.cshtml        # Home page
├── wwwroot/
│   ├── css/
│   │   ├── greedisland.css     # Custom game styling
│   │   └── site.css            # Base styles
│   └── js/
│       └── site.js             # JavaScript functionality
├── Migrations/                 # Database migrations
├── Program.cs                  # Application startup
└── README.md                   # This file
```

## 🌟 Key Features Explained

### Rarity System
- **Common**: Standard silver glow
- **Uncommon**: Green magical aura
- **Rare**: Purple mystical effects
- **Epic**: Red intense glow
- **Legendary**: Animated golden pulse (breathes!)

### Card Types
- **SS-1**: Spell cards with magical effects
- **SS-2**: Transformation abilities
- **SS-3**: Designated Pocket items
- **A**: Attack-type cards
- **B**: Defense-type cards
- **C**: Supplement/utility cards

### Responsive Behavior
- **Desktop**: Full card grid with hover effects
- **Tablet**: Adapted layout with touch-friendly buttons
- **Mobile**: Always-visible action icons, optimized spacing

## 🔧 Customization

### Adding New Card Types
1. Update the dropdown options in `Create.cshtml` and `Edit.cshtml`
2. Add corresponding CSS styles if needed

### Modifying Rarity Effects
1. Edit the rarity classes in `greedisland.css`
2. Adjust colors, glows, and animations as desired

### Changing Color Scheme
1. Update CSS custom properties in `greedisland.css`
2. Modify gradient stops and color values
3. Ensure proper contrast ratios

## 🐛 Troubleshooting

### Common Issues

**Database Connection Error**
```bash
# Reset database
dotnet ef database drop --context GreedDbContext
dotnet ef database update --context GreedDbContext
```

**Build Errors**
```bash
# Clean and rebuild
dotnet clean
dotnet build
```

**Port Already in Use**
```bash
# Run on different port
dotnet run --urls "http://localhost:5001"
```

### Browser Compatibility
- Chrome 90+
- Firefox 88+
- Safari 14+
- Edge 90+

## 📱 Mobile Support
- Responsive design for all screen sizes
- Touch-friendly interface
- Always-visible action buttons
- Optimized performance

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📄 License

This project is created for educational purposes as part of Programming Fundamentals Laboratory coursework.

## 👨‍🎓 Author

**Alexander Hoybia**
- Course: BSIT 31A2
- Subject: IT ELECTIVE 2
- Academic Year: 2025-2026

## 🙏 Acknowledgments

- Hunter x Hunter anime/manga for inspiration
- ASP.NET Core documentation and community
- Google Fonts for typography
- Bootstrap for responsive design foundation

---

*Built with ❤️ for the world of Hunter x Hunter and Greed Island*