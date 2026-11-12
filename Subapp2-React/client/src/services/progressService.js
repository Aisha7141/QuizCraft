// Fetches logged-in user's module progress from the API.
export async function getProgress(token) {
    const response = await fetch("/api/progress",{
        headers: {
            Authorization: `Bearer ${token}`
        }
    });

    if (!response.ok){
        throw new Error("Could not load module progress.");
    
    }

    return await response.json(); 
}