import axios from "axios";
import { useNavigate } from "react-router-dom";
import FormGame from "./FormGame";
import { uploadGameImage } from "../../helpers/gameImage";
import Footer from "../Footer/Footer";

const baseApiUrl = process.env.REACT_APP_API_URL;

const AppendGame = () => {
    const navigate = useNavigate();

    const addGame = async (gameTitle, gameDescription, gameGenre, gamePlatform, gameStudio, gamePublisher, gameReleaseDate, gamePrice, gameImage) => {
        const item = { title: gameTitle, description: gameDescription, genre: gameGenre, platform: gamePlatform, studio: gameStudio, publisher: gamePublisher, releaseDate: gameReleaseDate, price: Number(gamePrice) };
        try {
            const url = `${baseApiUrl}/games`;
            const response = await axios.post(url, item);
            const createdGame = response.data;
            if (gameImage) { await uploadGameImage(createdGame.id, gameImage); }
            navigate("/");
        }
        catch (error) {
            console.error("Unable to add game:", error);
        }
    };

    return (
        <div className="page-shell">
            <header className="page-title-container">
                <h1 className="page-title">Add Game</h1>
                <p className="page-subtitle">Add a new title to your GameWish collection</p>
            </header>
            <main className="page-content form-page-content">
                <section className="content-card form-card">
                    <FormGame addGame={addGame} />
                </section>
            </main>
            <Footer />
        </div>
    );
};

export default AppendGame;