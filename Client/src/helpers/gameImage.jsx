import axios from "axios";

const baseApiUrl = process.env.REACT_APP_API_URL;

export const getGameImageUrl = (game) => {
    if (!game?.hasImage) { return null; }
    return `${baseApiUrl}/games/${game.id}/image`;
};

export const uploadGameImage = async (gameId, imageFile) => {
    if (!imageFile) { return; }
    const formData = new FormData();
    formData.append("image", imageFile);
    await axios.post(`${baseApiUrl}/games/${gameId}/image`, formData);
};