# Store Product Tracker - Frontend

Angular frontend application for the Store Product Tracker system.

**Developed by:** holleyc  
**Contact:** chris57575@hotmail.com

## Overview

This is the frontend component of the Store Product Tracker application, built with Angular 17+ and Angular Material. It provides a modern, responsive interface for managing store inventory and products.

## Features

- **Product Management Interface**: Intuitive forms for adding and editing products
- **Data Tables**: Clean, sortable tables for viewing product listings
- **Dark/Light Theme**: Minimalistic theme switcher with smooth transitions
- **Responsive Design**: Works seamlessly on desktop and mobile devices
- **Material Design**: Clean, professional UI using Angular Material components

## Technology Stack

- **Angular 17+** - Frontend framework
- **Angular Material** - UI component library
- **TypeScript** - Type-safe JavaScript
- **RxJS** - Reactive programming
- **SCSS** - Styling with Sass

## Development Setup

### Prerequisites

- Node.js 18+
- Angular CLI (`npm install -g @angular/cli`)

### Installation

1. Navigate to the frontend directory:
   ```bash
   cd backend/frontend
   ```

2. Install dependencies:
   ```bash
   npm install
   ```

3. Start the development server:
   ```bash
   ng serve
   ```

4. Open your browser and navigate to `http://localhost:4200/`

## Project Structure

```
src/
├── app/
│   ├── components/          # UI components
│   │   ├── product-form/    # Product add/edit form
│   │   └── product-list/    # Product listing table
│   ├── services/            # HTTP and utility services
│   │   ├── product.service.ts   # Product API service
│   │   └── theme.service.ts     # Theme management service
│   ├── models/              # TypeScript interfaces
│   └── app.ts              # Main app component
├── styles.scss             # Global styles and theming
└── index.html              # Main HTML file
```

## Available Scripts

- `ng serve` - Start development server
- `ng build` - Build for production
- `ng test` - Run unit tests
- `ng lint` - Run linting

## API Integration

The frontend communicates with the .NET Core Web API backend running on `http://localhost:5000`. All API calls are handled through the ProductService.

## Theming

The application includes a custom dark/light theme switcher that:
- Remembers user preference in localStorage
- Respects system color scheme preference
- Provides smooth transitions between themes
- Uses clean, monochrome Material Design icons

## Building for Production

To build the application for production:

```bash
ng build --configuration=production
```

The build artifacts will be stored in the `dist/` directory.