#!/bin/bash

# Store Product Tracker Development Script
echo "Starting Store Product Tracker Development Environment"

# Check if required tools are available
if ! command -v dotnet &> /dev/null; then
    echo "Error: .NET Core is not installed or not in PATH"
    exit 1
fi

if ! command -v node &> /dev/null; then
    echo "Error: Node.js is not installed"
    exit 1
fi

if ! command -v ng &> /dev/null; then
    echo "Error: Angular CLI is not installed"
    echo "Run: npm install -g @angular/cli"
    exit 1
fi

# Set PATH for .NET
export PATH=$PATH:/home/xm7x/.dotnet

# Set PATH for Angular CLI
export PATH=$PATH:/home/xm7x/.npm-global/bin

echo "Starting Backend API server on http://localhost:5000"
echo "Starting Frontend development server on http://localhost:4200"
echo ""
echo "Press Ctrl+C to stop both servers"
echo ""

# Start backend API in background
cd backend
dotnet run --project StoreTracker.API &
BACKEND_PID=$!

# Wait a moment for backend to start
sleep 3

# Start frontend development server
cd ../backend/frontend
ng serve &
FRONTEND_PID=$!

# Function to cleanup background processes
cleanup() {
    echo ""
    echo "Stopping servers..."
    kill $BACKEND_PID $FRONTEND_PID 2>/dev/null
    exit 0
}

# Trap Ctrl+C
trap cleanup INT

# Wait for user to stop
wait