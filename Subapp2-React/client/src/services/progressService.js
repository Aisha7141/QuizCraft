// Fetches logged-in user's module progress from the API.
export async function getProgress() {
    const response = await fetch("/api/progress");

    if (!response.ok){
        throw new Error("Could not load module progress.");
    
    }

    return await response.json(); 
}