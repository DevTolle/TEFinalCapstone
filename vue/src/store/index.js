import Vue from 'vue'
import Vuex from 'vuex'
import axios from 'axios'
import CardService from '../services/CardService.js'

Vue.use(Vuex)

/*
 * The authorization header is set for axios when you login but what happens when you come back or
 * the page is refreshed. When that happens you need to check for the token in local storage and if it
 * exists you should set the header so that it will be attached to each request
 */
const currentToken = localStorage.getItem('token')

let currentUser = null;
if ((localStorage.getItem('user') && localStorage.getItem('user') != 'undefined')) {
  currentUser = JSON.parse(localStorage.getItem('user'));
}

if(currentToken && currentToken != 'undefined') {
  axios.defaults.headers.common['Authorization'] = `Bearer ${currentToken}`;
}

export default new Vuex.Store({
  state: {
    token: currentToken || '',
    user: currentUser || {}, // If a user is an admin, their user.role will be 'admin'
    DeckOfCards: [],
    lastSessionStarted: 0,
    deck: {},

    result: {
      amountCorrect: 0,
      amountAnswered: 0,
    }
  },
  mutations: {
    SET_AUTH_TOKEN(state, token) {
      state.token = token;
      localStorage.setItem('token', token);
      axios.defaults.headers.common['Authorization'] = `Bearer ${token}`
    },
    SET_USER(state, user) {
      state.user = user;
      localStorage.setItem('user',JSON.stringify(user));
    },
    LOGOUT(state) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      state.token = '';
      state.user = {};
      axios.defaults.headers.common = {};
    },
    SET_CARDS(state, arrayOfCards) {
      /*CardService.getCardsByDeck(id)
      .then(r => {
        if (r.status == 200) {
          state.DeckOfCards = r.data;
        }
      })*/
      state.DeckOfCards = arrayOfCards;
    },
    REFRESH_CARDS(state, id) {
      CardService.getCardsByDeck(id)
      .then(r => {
        if (r.status == 200) {
          state.DeckOfCards = r.data;
        }
      })
    },
    RESET_RESULTS(state){
      state.DeckOfCards = [];
      state.result.amountCorrect = 0;
      state.result.amountAnswered = 0;
    },
    QUESTION_ANSWERED(state, isCorrect){
      if(isCorrect){
        state.result.amountCorrect++;
      }
      state.result.amountAnswered++;
    },
    STORE_LAST_SESSION(state, lastSession){
      state.lastSessionStarted = lastSession;

    },
    STORE_DECK_NAME(state, deckName){
      state.deck = deckName;
    }
  }
})
