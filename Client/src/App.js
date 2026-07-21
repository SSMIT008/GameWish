import axios from "axios";
import React, { useEffect, useState, useCallback } from "react";
import { Link, Route, Routes, useLocation } from "react-router-dom";
import "./Styles/App.css";
import TableGames from "./layout/TableGames/TableGames";
import GameDetails from "./layout/GameDetails/GameDetails";
import Pagination from "./layout/Pagination/Pagination";
import AppendGame from "./layout/FormGame/AppendGame";
import Footer from "./layout/Footer/Footer";
import HologramPyramid from "./layout/HologramPyramid/HologramPyramid";

const baseApiUrl = process.env.REACT_APP_API_URL;

const App = () => {
  const [games, setGames] = useState([]);
  const [currentPage, setCurrentPage] = useState(1);
  const [totalPages, setTotalPages] = useState(0);
  const [pageSize] = useState(5);
  const location = useLocation();
  const loadGames = useCallback(async () => {
    try {
      const url = `${baseApiUrl}/games/page?pageNumber=${currentPage}&pageSize=${pageSize}`;
      const response = await axios.get(url);
      const totalPageCount = Math.ceil(response.data.totalCount / pageSize);
      setTotalPages(totalPageCount);

      if (totalPageCount === 0) {
        setCurrentPage(1);
        setGames([]);
        return;
      }

      if (currentPage > totalPageCount) {
        setCurrentPage(totalPageCount);
        return;
      }
      setGames(response.data.games);
    }
    catch (error) {
      console.error("Unable to load games:", error);
    }
  }, [currentPage, pageSize]);

  useEffect(() => {
    if (location.pathname === "/") {
      loadGames();
    }
  }, [loadGames, location.pathname]);

  const handlePageChange = (pageNumber) => {
    setCurrentPage(pageNumber);
  };

  return (
    <Routes>
      <Route path="/" element={
        <div className="page-shell">
          <header className="page-title-container">
            <h1 className="page-title">My Game Wishlist</h1>
            <p className="page-subtitle">Build, organize, and explore your personal game collection</p>
          </header>

          <main className="page-content">
            <section className="hologram-section">
              <HologramPyramid />
            </section>

            <section className="content-card">
              <TableGames games={games} />
              <Pagination currentPage={currentPage} totalPages={totalPages} pageSize={pageSize} onPageChange={handlePageChange} />
              <div className="page-actions">
                <Link to="/add" className="btn btn-primary-custom" >Add Game</Link>
              </div>
            </section>
          </main>

          <Footer />
        </div>
      }
      />

      <Route path="/games/:id" element={<GameDetails />} />

      <Route path="/add" element={<AppendGame />} />
    </Routes>
  );
};

export default App;