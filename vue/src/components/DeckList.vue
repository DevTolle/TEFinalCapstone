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
        <div class="button-control">
          <button
            type="button"
            class="btn btn-view card-btn"
            v-on:click="goToQuestionList(deck.deckID)"
          >
            View Deck
          </button>
          <button
            type="button"
            class="btn btn-edit card-btn"
            @click="goToEditDeck(deck.deckID)"
          >
            Edit Deck
          </button>
        </div>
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
    this.pullCurrentDecks();
  },

  methods: {
    goToQuestionList(deckId) {
      this.$router.push({ name: "getCardsByDeck", params: { id: deckId } });
    },

    goToAddDeck() {
      this.$router.push({ name: "addDeck" });
    },
    goToEditDeck(deckId) {
      this.$router.push({ name: "modifyDeck", params: { id: deckId } });
    },
    pullCurrentDecks() {
      DeckService.getAllDecksByUserId().then((response) => {
        if (response.status == 200) {
          this.listOfDecks = response.data;
        }
      });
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
  /*width: fit-content;*/
  margin-bottom: 20px;
  /* flex-grow: 1; */
}
.card-holder {
  display: flex;
  justify-content: space-between;
  flex-wrap: wrap;
  flex-grow: 1;
}

/* .card {
  box-shadow: 5px 5px 10px 2px rgba(0, 0, 0, 0.8);
  background: black;
  display: flex;
  justify-content: space-between;
  margin: 20px 20px 20px 0px;
  border-radius: 10px;
  height: 300px;
  max-width: fit-content;
  overflow: auto;
  overflow-wrap: break-word;
  background-color: white;
  text-align: center;
  flex-grow: 1;
  min-width: 200px;
} */

.card > h4 {
  word-break: break-word;
}
.card-title {
  text-align: center;
  margin: 20px 20px 20px 20px;
  grid-area: name;
}
.btn {
  color: white;
  background-color: black;
  margin: 1em;
  text-align: center;
  align-items: center;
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
.btn-edit {
  grid-area: edit;
  height: fit-content;
  /* width: fit-content; */
  vertical-align: middle;
}
.btn-view {
  height: fit-content;
  grid-area: view;
}
</style>