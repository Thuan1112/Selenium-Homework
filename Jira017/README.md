# FinalPlaywright - Playwright + TypeScript Automation Framework

## Overview

FinalPlaywright is a complete end-to-end automation framework for both UI testing and API testing using Playwright and TypeScript.

This framework is designed for:

- Testing modern web applications
- Combining API and UI automation flows
- Following best practices like Page Object Model (POM), data-driven testing, and modular design

---

## Project Goals

- Automate critical workflows on Unsplash
- Validate user journeys by interacting with both backend (API) and frontend (UI)
- Demonstrate integration between API setup and UI validation
- Provide a scalable, maintainable structure for automation engineers

---

## Technical Features

- Built with Playwright and TypeScript
- Uses Page Object Model (POM) for maintainable UI automation
- Modular API client with TypeScript DTOs for strong typing
- Test data managed separately in `test-data/`
- Configurable Playwright settings for browser, retries, reporting
- Supports both API-first testing and pure UI testing
- Easily extendable for CI/CD integration

---

## Project Structure

FinalPlaywright
├── constant
│ └── endpoints.ts - API endpoint definitions
├── core
│ ├── api
│ │ └── api-client.ts - API request handling
│ ├── browser
│ │ └── browser-management.ts - Browser context management
│ ├── element
│ │ └── element.ts - Common element utilities
│ ├── fixture
│ │ └── browser-fixture.ts - Browser fixture setup
│ └── utils
│ ├── data-storage.ts - Temporary data storage utilities
│ └── page-utils.ts - Utility functions for pages
├── data-object
│ └── account.ts - Account-related data models
├── page-object
│ ├── base-page.ts
│ ├── home-page.ts
│ ├── login-page.ts
│ └── profile-page.ts
├── service
│ ├── response-dto
│ │ └── photo-response-dto.ts - API response type definitions
│ └── photo-service.ts - Photo-related API services
├── test-data
│ └── login-data.ts - Login test data
├── tests
│ ├── api
│ │ └── like-photo.spec.ts - API test for liking photos
│ └── ui
│ ├── hook.ts - Hooks for UI tests
│ ├── list-of-liked-photos.spec.ts
│ ├── update-profile.spec.ts
│ └── view-photographer-profile.spec.ts
├── test-results - Test output folder
├── playwright.config.ts - Playwright configuration
├── package.json - Project dependencies
└── package-lock.json

---

## Run Test

### Run all tests

- `npx playwright test`

### Run only API tests

- `npx playwright test tests/api`

### Run only UI tests

- `npx playwright test tests/ui`

### Run a specific test

- `npx playwright test tests/ui/view-photographer-profile.spec.ts`

---

## How to Use the API (Unsplash OAuth2 Authentication)

To run API tests (e.g., like photos via API), you need an access token. Follow these steps to set it up:

### Step 1: Login to Unsplash

Login with your account at https://unsplash.com/login

### Step 2: Register a New Application

- Go to https://unsplash.com/oauth/applications
- Click "Create New Application"
- Fill in required info (name, description, website, etc.)
- Set Redirect URI (example: https://localhost/callback)
- Check all required permissions (public, write_likes, etc.)
- Click Save

### Step 3: Get Authorization Code

- In application details, scroll to Redirect URI & Permissions
- Click "Authorize"
- The browser will redirect to your redirect URI and append `code=XXXX` in the URL
- Copy this code

### Step 4: Generate Access Token

Make a POST request to `https://unsplash.com/oauth/token` with these parameters in the request body (x-www-form-urlencoded):

- client_id: Your Access Key
- client_secret: Your Secret Key
- redirect_uri: Your Redirect URI
- code: Your Authorization Code
- grant_type: authorization_code

### Step 5: Where to Set the Token

- Add the token in `data-object/account.ts`
- The framework uses this token in `photo-service.ts` for API actions like liking and unliking photos

---

## Configuration

All Playwright settings (browser, base URL, retries, reporters) are defined in: `playwright.config.ts`

---

## Design Principles

- Page Object Model (POM): UI locators and actions are encapsulated per page
- Separation of concerns: API services, test data, DTOs, and test logic are modular
- Reusable fixtures: Browser and API contexts are reusable across tests
- Data-driven testing: Externalize test data for flexibility

---

## Notes

Ensure that you set valid credentials and access token in `test-data/login-data.ts`.
API setup for the like photo scenario is handled through `photo-service.ts` and `like-photo.spec.ts`.
