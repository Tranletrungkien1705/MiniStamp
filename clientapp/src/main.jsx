import React from 'react'
import { createRoot } from 'react-dom/client'
import { HashRouter } from 'react-router-dom'
import App from './App.jsx'
import RowDetailHost from './components/RowDetailHost.jsx'
import './vinacore-ui/styles/vinacore-responsive.css'
import './styles.css'

createRoot(document.getElementById('root')).render(
  <HashRouter>
    <App />
    <RowDetailHost />
  </HashRouter>
)
