# Frontend Setup

## Environment Variables

Create a `.env.local` file in the frontend directory with the following content:

```
NEXT_PUBLIC_API_URL=http://localhost:5000/api
```

## Running the Application

1. Install dependencies:

   ```bash
   npm install
   ```

2. Start the development server:

   ```bash
   npm run dev
   ```

3. Open [http://localhost:3000](http://localhost:3000) in your browser.

## Available Scripts

- `npm run dev` - Start development server
- `npm run build` - Build for production
- `npm run start` - Start production server
- `npm run lint` - Run ESLint

## Project Structure

- `src/app/` - Next.js app directory
- `src/components/` - Reusable React components
- `src/hooks/` - Custom React hooks
- `src/services/` - API services
- `src/types/` - TypeScript type definitions
- `src/utils/` - Utility functions


