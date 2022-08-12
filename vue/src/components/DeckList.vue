<template>
  <div>
    <div class="main">
      <h3 class="btn-description">My Decks:</h3>
      <button
        v-on:click="goToAddDeck"
        type="button"
        class="btn btn-primary btn-description"
        v-if="$store.state.token"
      >
        Add a Deck
      </button>
    </div>
    <br />
    <div class="card-holder">
      <div v-for="deck of listOfDecks" v-bind:key="deck.deckId" class="card">
        <h4 class="card-title">{{ deck.deckName }}</h4>
        <button
          type="button"
          class="btn"
          v-on:click="goToStudySession(deck.deckID)"
        >
          View Deck
        </button>
      </div>
    </div>
  </div>
</template>

<script>
import DeckService from "../services/DeckService.js";

export default {
  name: "deckList",
  data() {
    return {
      listOfDecks: [],
    };
  },

  created() {
    DeckService.getAllDecksByUserId().then((response) => {
      if (response.status == 200) {
        this.listOfDecks = response.data;
      }
    });
  },

  methods: {
    goToStudySession(deckId) {
      this.$router.push({ name: "getCardsByDeck", params: { id: deckId } });
    },

    goToAddDeck() {
      this.$router.push({ name: "addDeck" });
    },
  },
};
</script>

<style>
.deck {
  /* width: 100vw; */
  width: 100%;
  max-width: 100vw;
}

.deck > h3 {
  color: #48483a;
  width: fit-content;
  margin-bottom: 20px;
  /* flex-grow: 1; */
}
.card-holder {
  display: flex;
  justify-content: space-between;
  flex-wrap: wrap;
  flex-grow: 1;
}
.card {
  background: black;
  display: inline-flex;
  justify-content: space-between;
  margin: 20px 20px 20px 0px;
  border-radius: 10px;
  border-color: black;
  border: 20px 20px 20px 20px;
  height: 300px;
  max-width: max-content;
  background-color: white;
  text-align: center;
  flex-grow: 1;
  min-width: 200px;
}
.btn {
  color: white;
  background-color: black;
  margin: 1em;
  text-align: center;
  align-items: center;
}
.card-title {
  text-align: center;
  margin: 20px 20px 20px 20px;
}

.btn-description {
  display: block;
}
.main {
  display: inline-flex;
  vertical-align: middle;
  justify-content: center;
  align-items: center;
 
}
</style>